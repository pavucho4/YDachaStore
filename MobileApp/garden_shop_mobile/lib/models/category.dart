import 'package:json_annotation/json_annotation.dart';

part 'category.g.dart';

@JsonSerializable()
class Category {
  final int id;
  final String name;
  final String? description;
  final String? imageUrl;
  @JsonKey(defaultValue: "0001-01-01T00:00:00Z")
  final String createdAt;

  Category({
    required this.id,
    required this.name,
    this.description,
    this.imageUrl,
    this.createdAt = "0001-01-01T00:00:00Z",
  });

  factory Category.fromJson(Map<String, dynamic> json) => _$CategoryFromJson(json);

  Map<String, dynamic> toJson() => _$CategoryToJson(this);

  @override
  bool operator ==(Object other) =>
      identical(this, other) ||
      other is Category &&
          runtimeType == other.runtimeType &&
          id == other.id;

  @override
  int get hashCode => id.hashCode;
} 