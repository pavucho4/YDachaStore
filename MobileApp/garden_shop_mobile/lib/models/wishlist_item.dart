import 'package:udacha_mobile/models/product.dart';

class WishlistItem {
  final int id;
  final int productId;
  final Product product;
  final DateTime addedAt;

  WishlistItem({
    required this.id,
    required this.productId,
    required this.product,
    required this.addedAt,
  });

  static int _parseInt(dynamic value) {
    if (value == null) return 0;
    if (value is int) return value;
    if (value is String) return int.tryParse(value) ?? 0;
    if (value is double) return value.toInt();
    return 0;
  }

  factory WishlistItem.fromJson(Map<String, dynamic> json) {
    return WishlistItem(
      id: _parseInt(json['id']),
      productId: _parseInt(json['productId']),
      product: Product.fromJson(json['product'] as Map<String, dynamic>),
      addedAt: DateTime.parse(json['addedAt'] as String),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'productId': productId,
      'product': product.toJson(),
      'addedAt': addedAt.toIso8601String(),
    };
  }
} 