import 'package:flutter/material.dart';
import '../models/order_form.dart';

class CheckoutScreen extends StatefulWidget {
  final Function(OrderForm) onSubmit;

  const CheckoutScreen({
    super.key,
    required this.onSubmit,
  });

  @override
  State<CheckoutScreen> createState() => _CheckoutScreenState();
}

class _CheckoutScreenState extends State<CheckoutScreen> {
  final _formKey = GlobalKey<FormState>();
  final _orderForm = OrderForm();

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Оформление заказа'),
      ),
      body: Form(
        key: _formKey,
        child: ListView(
          padding: const EdgeInsets.all(16),
          children: [
            TextFormField(
              decoration: const InputDecoration(
                labelText: 'ФИО*',
                hintText: 'Введите ваше полное имя',
              ),
              validator: (value) {
                if (value == null || value.isEmpty) {
                  return 'Пожалуйста, введите ваше ФИО';
                }
                return null;
              },
              onSaved: (value) => _orderForm.name = value ?? '',
            ),
            const SizedBox(height: 16),
            TextFormField(
              decoration: const InputDecoration(
                labelText: 'Телефон*',
                hintText: '+7 (999) 999-99-99',
              ),
              keyboardType: TextInputType.phone,
              validator: (value) {
                if (value == null || value.isEmpty) {
                  return 'Пожалуйста, введите номер телефона';
                }
                return null;
              },
              onSaved: (value) => _orderForm.phone = value ?? '',
            ),
            const SizedBox(height: 16),
            TextFormField(
              decoration: const InputDecoration(
                labelText: 'Email*',
                hintText: 'example@email.com',
              ),
              keyboardType: TextInputType.emailAddress,
              validator: (value) {
                if (value == null || value.isEmpty) {
                  return 'Пожалуйста, введите email';
                }
                if (!value.contains('@')) {
                  return 'Пожалуйста, введите корректный email';
                }
                return null;
              },
              onSaved: (value) => _orderForm.email = value ?? '',
            ),
            const SizedBox(height: 16),
            TextFormField(
              decoration: const InputDecoration(
                labelText: 'Улица*',
                hintText: 'Введите улицу и номер дома',
              ),
              validator: (value) {
                if (value == null || value.isEmpty) {
                  return 'Пожалуйста, введите адрес';
                }
                return null;
              },
              onSaved: (value) => _orderForm.street = value ?? '',
            ),
            const SizedBox(height: 16),
            TextFormField(
              decoration: const InputDecoration(
                labelText: 'Город*',
                hintText: 'Введите город',
              ),
              validator: (value) {
                if (value == null || value.isEmpty) {
                  return 'Пожалуйста, введите город';
                }
                return null;
              },
              onSaved: (value) => _orderForm.city = value ?? '',
            ),
            const SizedBox(height: 16),
            TextFormField(
              decoration: const InputDecoration(
                labelText: 'Регион*',
                hintText: 'Введите регион',
              ),
              validator: (value) {
                if (value == null || value.isEmpty) {
                  return 'Пожалуйста, введите регион';
                }
                return null;
              },
              onSaved: (value) => _orderForm.region = value ?? '',
            ),
            const SizedBox(height: 16),
            TextFormField(
              decoration: const InputDecoration(
                labelText: 'Почтовый индекс*',
                hintText: 'Введите почтовый индекс',
              ),
              keyboardType: TextInputType.number,
              validator: (value) {
                if (value == null || value.isEmpty) {
                  return 'Пожалуйста, введите почтовый индекс';
                }
                return null;
              },
              onSaved: (value) => _orderForm.postalCode = value ?? '',
            ),
            const SizedBox(height: 16),
            TextFormField(
              decoration: const InputDecoration(
                labelText: 'Примечание к заказу',
                hintText: 'Дополнительная информация по заказу',
              ),
              maxLines: 3,
              onSaved: (value) => _orderForm.notes = value,
            ),
            const SizedBox(height: 24),
            ElevatedButton(
              onPressed: () {
                if (_formKey.currentState!.validate()) {
                  _formKey.currentState!.save();
                  widget.onSubmit(_orderForm);
                }
              },
              child: const Text('Подтвердить заказ'),
            ),
          ],
        ),
      ),
    );
  }
} 