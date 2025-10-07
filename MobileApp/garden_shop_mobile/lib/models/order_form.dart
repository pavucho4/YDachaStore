class OrderForm {
  String name;
  String phone;
  String email;
  String street;
  String city;
  String region;
  String postalCode;
  String? notes;

  OrderForm({
    this.name = '',
    this.phone = '',
    this.email = '',
    this.street = '',
    this.city = '',
    this.region = '',
    this.postalCode = '',
    this.notes,
  });

  Map<String, dynamic> toJson() {
    return {
      'name': name,
      'phone': phone,
      'email': email,
      'street': street,
      'city': city,
      'region': region,
      'postalCode': postalCode,
      'notes': notes,
    };
  }
} 