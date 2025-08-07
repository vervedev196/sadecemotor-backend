-- # Classified Ad Database

INSERT INTO accelerate_packages (id, accelerate_place, created_by, created_at, description, features, modified_by, modified_at, name)
VALUES ('491b11f9-1d6e-4419-be14-344109abbc39', 'ShowInExplore', 'admin', TIMESTAMPTZ '2024-04-04T11:36:01.207447Z', 'İlanınız anasayfada görüntülensin.', '[
  "%60 Daha Görünür Olun.",
  "Hızlı Geri Dönüş Alın",
  "Hızlı Geri Dönüş Alın"
]', NULL, NULL, 'Keşfette öne çıkartma');
INSERT INTO accelerate_packages (id, accelerate_place, created_by, created_at, description, features, modified_by, modified_at, name)
VALUES ('8bf37cf6-c674-464d-ab68-af1ee92ff70b', 'ShowAtTop', 'admin', TIMESTAMPTZ '2024-04-04T11:36:01.20745Z', 'İlanınız listelemelerde daha yukarıda görüntülensin.', '[
  "%60 Daha Görünür Olun.",
  "Hızlı Geri Dönüş Alın",
  "Hızlı Geri Dönüş Alın"
]', NULL, NULL, 'En Yukarıda Görün');
INSERT INTO accelerate_packages (id, accelerate_place, created_by, created_at, description, features, modified_by, modified_at, name)
VALUES ('e24d9b1d-4148-474e-972d-600a9bc04ebc', 'Showcase', 'admin', TIMESTAMPTZ '2024-04-04T11:36:01.207448Z', 'İlanınız anasayfada görüntülensin.', '[
  "%60 Daha Görünür Olun.",
  "Hızlı Geri Dönüş Alın",
  "Hızlı Geri Dönüş Alın"
]', NULL, NULL, 'Ana sayfa Vitrin ekleme');
INSERT INTO accelerate_packages (id, accelerate_place, created_by, created_at, description, features, modified_by, modified_at, name)
VALUES ('e4ba716e-3e88-45e3-9030-c4560f0c25d7', 'ShowInCategoryPage', 'admin', TIMESTAMPTZ '2024-04-04T11:36:01.207449Z', 'İlanınız listelemelerde daha yukarıda görüntülensin.', '[
  "%60 Daha Görünür Olun.",
  "Hızlı Geri Dönüş Alın",
  "Hızlı Geri Dönüş Alın"
]', NULL, NULL, 'Kategori Sayfasına ekleme');
INSERT INTO accelerate_packages (id, accelerate_place, created_by, created_at, description, features, modified_by, modified_at, name)
VALUES ('fbbaedf3-80e0-4ba3-b6ec-b81758675929', 'MakeDifferent', 'admin', TIMESTAMPTZ '2024-04-04T11:36:01.207444Z', 'Kalın Yazı ve Renkli Çerçeve ile ilanınızın satışını hızlandırın.', '[]', NULL, NULL, 'İlanınız farklı görünsün');

INSERT INTO accelerate_packages (id, accelerate_place, created_by, created_at, description, features, is_popular, modified_by, modified_at, name, "order", "Required")
VALUES ('b630181c-2def-4847-9cd8-65666533a697', 'ExtraClassifiedAdQuota', 'admin', TIMESTAMPTZ '2024-05-06T08:13:04.171442Z', 'Ekstra 1 tane ilan yayınlama hakkı alın', '[]', TRUE, NULL, NULL, 'Ek İlan Yayınlama Hakkı', 0, FALSE);

---
INSERT INTO categories (id, big_cover_photo, category_type, image_url, name, "order", parent_category_id)
VALUES ('13d9c06b-e63b-4152-a247-893af23a8a2f', FALSE, 'Accessory', '/classifieds-service/category/acc.png', 'Aksesuar & Lastik', 3, NULL);
INSERT INTO categories (id, big_cover_photo, category_type, image_url, name, "order", parent_category_id)
VALUES ('da70b8e0-a6a0-41c8-bb85-637433cbc321', FALSE, 'Parts', '/classifieds-service/category/parts.png', 'YedekParça & Teknik Ekipman', 2, NULL);
INSERT INTO categories (id, big_cover_photo, category_type, image_url, name, "order", parent_category_id)
VALUES ('e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', TRUE, 'Motorcycle', '/classifieds-service/category/motorcycle.png', 'Motosiklet', 1, NULL);

---

INSERT INTO classified_ad_filters (id, "CreatedBy", "CreatedUtc", description, filter_type, "ImageUrl", "ModifiedBy", "ModifiedUtc", "Order", query, title)
VALUES ('30a4f0f0-7a64-4f43-a77a-966114e62e11', 'Migration', TIMESTAMPTZ '2024-04-23T00:36:34.816049Z', '500.000tl <br/> Altında <br/> Endro Motorlar', 'MostSearched', '/classifieds-service/filters/pngwing-4.png', NULL, NULL, 4, '{
  "categoryType": 0,
  "vehicleTypeIds": [
    "f74d09da-4675-4369-bffd-f59ca24bb318"
  ],
  "maxPrice": 500000.0
}', 'Doğa Dostu');
INSERT INTO classified_ad_filters (id, "CreatedBy", "CreatedUtc", description, filter_type, "ImageUrl", "ModifiedBy", "ModifiedUtc", "Order", query, title)
VALUES ('833d67c8-a344-430a-9094-65a7f16451cb', 'Migration', TIMESTAMPTZ '2024-04-23T00:36:34.816048Z', 'Yeni başlayanlar için <br/> küçüük hacimli <br/> süper sportlar', 'MostSearched', '/classifieds-service/filters/pngwing-2.png', NULL, NULL, 2, '{
  "categoryType": 0,
  "vehicleTypeIds": [
    "9ba3034b-258f-4bdb-8280-1fd885d21038"
  ]
}', 'Super Sport');
INSERT INTO classified_ad_filters (id, "CreatedBy", "CreatedUtc", description, filter_type, "ImageUrl", "ModifiedBy", "ModifiedUtc", "Order", query, title)
VALUES ('cc0342e8-6f8f-430f-9e46-779b5887a563', 'Migration', TIMESTAMPTZ '2024-04-23T00:36:34.816049Z', '250.000tl <br/> Altında <br/> Scooterlar', 'MostSearched', '/classifieds-service/filters/pngwing-3.png', NULL, NULL, 3, '{
  "categoryType": 0,
  "vehicleTypeIds": [
    "6302418e-6dde-4d18-8943-4d6c1d2bcf75"
  ],
  "maxPrice": 250000.0
}', 'Şehir İçi');
INSERT INTO classified_ad_filters (id, "CreatedBy", "CreatedUtc", description, filter_type, "ImageUrl", "ModifiedBy", "ModifiedUtc", "Order", query, title)
VALUES ('ce98822b-ceeb-474c-a092-ec64767d4cef', 'Migration', TIMESTAMPTZ '2024-04-23T00:36:34.816046Z', '100.000tl <br/> Altında <br/> Motorsikletler', 'MostSearched', '/classifieds-service/filters/pngwing-1.png', NULL, NULL, 1, '{
  "categoryType": 0,
  "maxPrice": 100000.0
}', 'Bütçe Dostu');


---

INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('08ecc47c-50b9-436d-91ae-ad348b5931e2', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Silindir Sayısı');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('4881e72b-119e-4768-9c9c-3055b1385f58', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Motor Gücü');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('49e56da1-63c1-4d69-ab65-8f167b77fecd', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Yıl');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('4df9cc53-89f3-4043-b830-34ee913cfd1d', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'KM');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Aksesuar');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('a5e67957-0e82-4c86-9397-cf8326fa60b1', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Vites');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('a6f02467-336f-4aa1-af36-2bf3d7434ec4', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Araç Durumu');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('ab9d84ca-5238-4bd0-812a-d010c71220cd', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Muayene Geçerlilik Tarihi');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('ad9987c4-412d-4c76-9c2e-5264a9a22380', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Renk');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('ca2758c6-1665-4ffd-b48b-58027c881a49', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Motor Hacmi');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('cc01df6b-d227-4205-8e20-68269791c19e', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Soğutma');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('d84ff00b-ddd9-46ec-9086-a6d7f6161b59', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Zamanlama');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Güvenlik');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('f344fdb7-42e4-46e7-9c66-f015c71c8618', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Takaslı');
INSERT INTO metadata_types (id, category_id, group_id, name)
VALUES ('fd370dcd-55a6-4eda-972c-7e8d5c884c0f', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', NULL, 'Kimden');

---

INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('1e9265db-4447-4b10-896c-9fef18bd2390', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'Dropdown', TRUE, 'Detail', 'Motor Gücü', NULL, 'Unknown', '4881e72b-119e-4768-9c9c-3055b1385f58', FALSE, 4, '2600', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('4acf82ad-1bf8-4ce2-81ad-18f2a8296904', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'Dropdown', TRUE, 'Detail', 'Takaslı', NULL, 'Unknown', 'f344fdb7-42e4-46e7-9c66-f015c71c8618', FALSE, 4, '2600', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('4fe5fb9e-0256-4ee1-92c3-431d312c9ce2', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'CheckboxGroup', TRUE, 'AdditionalDetail', 'Aksesuar', NULL, 'Unknown', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', TRUE, 2, '', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('537129ce-7881-49eb-bd7a-40872345763f', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'Dropdown', TRUE, 'Detail', 'Soğutma', NULL, 'Unknown', 'cc01df6b-d227-4205-8e20-68269791c19e', FALSE, 4, '...', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('539c644f-2a00-4cb5-9651-74a9b0f775c0', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'DateTime', TRUE, 'Detail', 'Muayene Geçerlilik Tarihi', NULL, 'Unknown', 'ab9d84ca-5238-4bd0-812a-d010c71220cd', FALSE, 5, '03.05.2025', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('7b2af9b3-e192-4ff6-93fa-fc9621873fcc', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'Dropdown', TRUE, 'Detail', 'Vites', NULL, 'Unknown', 'a5e67957-0e82-4c86-9397-cf8326fa60b1', FALSE, 4, '3', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('815eb3a2-1679-4f33-8bf9-4bd370d010cd', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'NumberInput', TRUE, 'Detail', 'Yıl', NULL, 'Unknown', '49e56da1-63c1-4d69-ab65-8f167b77fecd', FALSE, 1, '2024', TRUE, '[
  {
    "type": 0,
    "value": "0"
  },
  {
    "type": 1,
    "value": "2100"
  }
]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('9f43bce6-6b17-47a1-a6f9-763148edc396', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'Dropdown', TRUE, 'Detail', 'Kimden', NULL, 'Unknown', 'fd370dcd-55a6-4eda-972c-7e8d5c884c0f', FALSE, 4, '2600', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('b9b1755f-5d4e-4eee-8491-e67815e872a4', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'Dropdown', TRUE, 'Detail', 'Zamanlana', NULL, 'Unknown', 'd84ff00b-ddd9-46ec-9086-a6d7f6161b59', FALSE, 4, '...', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('ca9305a5-2ce8-44ec-9b87-d7618262e0a5', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'NumberInput', TRUE, 'Detail', 'KM', NULL, 'Unknown', '4df9cc53-89f3-4043-b830-34ee913cfd1d', FALSE, 2, '2600', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('ce5d48d5-8de6-4e32-a8b1-2b6359f8a55b', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'Dropdown', TRUE, 'Detail', 'Araç Durumu', NULL, 'Unknown', 'a6f02467-336f-4aa1-af36-2bf3d7434ec4', FALSE, 4, '...', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('d71c67c8-6ec1-4e13-94f8-1c86271fc154', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'Dropdown', TRUE, 'Detail', 'Renk', NULL, 'Unknown', 'ad9987c4-412d-4c76-9c2e-5264a9a22380', FALSE, 4, 'Blue', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('e6ddbf7f-3095-4636-8ada-242d66a728a0', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'Dropdown', TRUE, 'Detail', 'Silindir Sayısı', NULL, 'Unknown', '08ecc47c-50b9-436d-91ae-ad348b5931e2', FALSE, 4, '1', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('e9ee38e8-e590-48bb-84d4-d3ab38e0e7ba', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'CheckboxGroup', TRUE, 'AdditionalDetail', 'Güvenlik', NULL, 'Unknown', 'e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', TRUE, 1, '', TRUE, '[]');
INSERT INTO metadata_forms (id, category_id, control_type, filterable, form_type, label, mask, mask_type, metadata_type_id, multiple_selection, "order", placeholder, required, validation_rules)
VALUES ('eaa2ba8e-ebc4-4f33-b27c-382867593d02', 'e9675d1b-cd4f-41c7-87b5-8105e3ec0cc7', 'Dropdown', TRUE, 'Detail', 'Motor Hacmi', NULL, 'Unknown', 'ca2758c6-1665-4ffd-b48b-58027c881a49', FALSE, 3, '2600', TRUE, '[]');

UPDATE metadata_forms SET "order" = 3, placeholder = 'Seçiniz'
WHERE id = '1e9265db-4447-4b10-896c-9fef18bd2390';

UPDATE metadata_forms SET "order" = 10, placeholder = 'Seçiniz'
WHERE id = '4acf82ad-1bf8-4ce2-81ad-18f2a8296904';

UPDATE metadata_forms SET placeholder = 'Seçiniz'
WHERE id = '4fe5fb9e-0256-4ee1-92c3-431d312c9ce2';

UPDATE metadata_forms SET "order" = 7, placeholder = 'Seçiniz'
WHERE id = '537129ce-7881-49eb-bd7a-40872345763f';

UPDATE metadata_forms SET "order" = 12, placeholder = 'Tarih Giriniz'
WHERE id = '539c644f-2a00-4cb5-9651-74a9b0f775c0';

UPDATE metadata_forms SET "order" = 6, placeholder = 'Seçiniz'
WHERE id = '7b2af9b3-e192-4ff6-93fa-fc9621873fcc';

UPDATE metadata_forms SET "order" = 11, placeholder = 'Seçiniz'
WHERE id = '9f43bce6-6b17-47a1-a6f9-763148edc396';

UPDATE metadata_forms SET placeholder = 'Seçiniz'
WHERE id = 'b9b1755f-5d4e-4eee-8491-e67815e872a4';

UPDATE metadata_forms SET "order" = 1, placeholder = 'KM Giriniz'
WHERE id = 'ca9305a5-2ce8-44ec-9b87-d7618262e0a5';

UPDATE metadata_forms SET "order" = 9, placeholder = 'Seçiniz'
WHERE id = 'ce5d48d5-8de6-4e32-a8b1-2b6359f8a55b';

UPDATE metadata_forms SET "order" = 8, placeholder = 'Seçiniz'
WHERE id = 'd71c67c8-6ec1-4e13-94f8-1c86271fc154';

UPDATE metadata_forms SET "order" = 5, placeholder = 'Seçiniz'
WHERE id = 'e6ddbf7f-3095-4636-8ada-242d66a728a0';

UPDATE metadata_forms SET placeholder = 'Seçiniz'
WHERE id = 'e9ee38e8-e590-48bb-84d4-d3ab38e0e7ba';

UPDATE metadata_forms SET "order" = 2, placeholder = 'Seçiniz'
WHERE id = 'eaa2ba8e-ebc4-4f33-b27c-382867593d02';
---

INSERT INTO metadata_type_configs (id, constant_type, "CreatedBy", "CreatedUtc", metadata_type_id, "ModifiedBy", "ModifiedUtc", "order", show_in_list)
VALUES ('2b77a41f-249f-4e42-b225-5f84a0f460d1', 'EngineDisplacement', 'Migration', TIMESTAMPTZ '2024-04-04T11:36:01.282048Z', 'ca2758c6-1665-4ffd-b48b-58027c881a49', NULL, NULL, 2, TRUE);
INSERT INTO metadata_type_configs (id, constant_type, "CreatedBy", "CreatedUtc", metadata_type_id, "ModifiedBy", "ModifiedUtc", "order", show_in_list)
VALUES ('422a0392-e705-4f83-9f31-2144c830dc04', 'Kilometer', 'Migration', TIMESTAMPTZ '2024-04-04T11:36:01.282049Z', '4df9cc53-89f3-4043-b830-34ee913cfd1d', NULL, NULL, 3, TRUE);
INSERT INTO metadata_type_configs (id, constant_type, "CreatedBy", "CreatedUtc", metadata_type_id, "ModifiedBy", "ModifiedUtc", "order", show_in_list)
VALUES ('a42400a7-e71f-4ad7-8999-80f0bbbd0a26', 'Year', 'Migration', TIMESTAMPTZ '2024-04-04T11:36:01.282047Z', '49e56da1-63c1-4d69-ab65-8f167b77fecd', NULL, NULL, 1, TRUE);

---

INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('08d4d0d0-2722-41e3-aaa9-46a5520e9893', 'fd370dcd-55a6-4eda-972c-7e8d5c884c0f', 'Kurumsal Satıcı');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('13d4e077-90d5-497f-80d1-ae1aeb62d6d8', 'd84ff00b-ddd9-46ec-9086-a6d7f6161b59', '3 silindir');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('14ca180e-af7c-48b1-baa7-b71836bcfbb4', 'e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', 'Airbag');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('17dac4c7-7f4e-4acd-b76d-ba89fa7bedee', 'cc01df6b-d227-4205-8e20-68269791c19e', 'Sıvı');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('1bed7c3d-320f-49b0-9c86-0c634952d30a', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'Koltuk Altı Bagaj');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('201a9f49-7266-4616-864b-190ce8b31a83', 'a5e67957-0e82-4c86-9397-cf8326fa60b1', '5 vites');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('2ff697f2-2b83-4bb1-b871-3dc27b4c8d68', 'cc01df6b-d227-4205-8e20-68269791c19e', 'Yağ');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('35b0bfda-c8fb-4dc7-a981-1a37ecf74272', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'GPS');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('47b2405b-b88a-4a61-bc77-8f6f4b41f0fa', 'e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', 'ABS');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('47d9cdb2-9db8-4b5f-8a9b-9ab75139472f', 'fd370dcd-55a6-4eda-972c-7e8d5c884c0f', 'Sahibinden');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('4dbd57d1-9039-462a-97b8-db7d0bccdc3f', 'e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', 'Çekiş Kontrolü');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('51067369-cc11-4541-93de-559af63a3b5d', 'e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', 'İmmobilizer');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('51cbb53f-b5ee-4e7e-96b5-62bb6ba858b8', 'e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', 'Sırt Desteği');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('562c0f12-6fcb-47ef-b1fd-b50904fa9458', 'ad9987c4-412d-4c76-9c2e-5264a9a22380', 'Beyaz');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('5d90ca35-8ccf-4993-8b6f-820ba8372fa8', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'Çift Ayak');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('5ec2eb2d-cc29-4586-937a-ec9d1ad87a3e', 'a6f02467-336f-4aa1-af36-2bf3d7434ec4', 'Yeni');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('64364eae-3687-4555-bae5-8504759c883a', 'ad9987c4-412d-4c76-9c2e-5264a9a22380', 'Siyah');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('682e00af-798a-4f27-800d-e43c939f4991', '4881e72b-119e-4768-9c9c-3055b1385f58', '120PS');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('6d87a4e3-9654-4594-8d45-b3f41fa956b1', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'Isıtmalı Elcik');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('70c90c08-61f5-42ca-802a-177115e7871a', 'cc01df6b-d227-4205-8e20-68269791c19e', 'Hava');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('71f43325-a216-4943-b522-13257b40136b', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'Çanta Sistemi (Üçlü)');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('72d8229d-0fad-480c-a6d4-c5c5ebf896b3', 'e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', 'Alarm');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('7a4dc027-baa6-4c17-bbc4-28da92d0673b', 'ad9987c4-412d-4c76-9c2e-5264a9a22380', 'Kırmızı');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('8791e2d9-2ae4-4919-a83e-3fbd4221e398', 'ca2758c6-1665-4ffd-b48b-58027c881a49', '890cc');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('894f7532-3569-4ebf-bffa-1c6a0143d1b0', 'ad9987c4-412d-4c76-9c2e-5264a9a22380', 'Mavi');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('8dde4a41-5dfe-447b-a62b-4526b9b46801', 'd84ff00b-ddd9-46ec-9086-a6d7f6161b59', '4-zamanlı');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('91d02f6d-4d4c-4dc5-ba49-eeb93dea7165', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'Arka Bagaj');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('922214de-411c-4564-ab5d-025c89b33f56', 'f344fdb7-42e4-46e7-9c66-f015c71c8618', 'Hayır');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('98472a2e-5e33-4eb8-b5ec-beab387cc7a9', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'LED Sinyal');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('9bdc37c5-0bf8-4f89-9b92-8b1c132e1a52', 'd84ff00b-ddd9-46ec-9086-a6d7f6161b59', '4 silindir');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('9cab7cd7-6141-4a31-bd0a-213969ebff85', 'e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', 'CBS');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('a88bb60a-c416-48e3-b88f-ada566e39a5b', 'e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', 'Quick Shifter');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('af01182f-8d34-4c05-be6d-ac388e5ee32d', 'd84ff00b-ddd9-46ec-9086-a6d7f6161b59', '1 silindir');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('b57abb95-99cf-49ca-b393-3be5df7e9d97', 'a6f02467-336f-4aa1-af36-2bf3d7434ec4', 'İkinci el');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('b8d09271-1920-428c-8bf0-36ac163d2a83', 'd84ff00b-ddd9-46ec-9086-a6d7f6161b59', '2 silindir');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('c66bc941-aca0-4dc7-ba3f-6d278d15756d', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'Ön Cam');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('d4d612eb-24d5-489f-85f7-3b6a3d433070', 'a5e67957-0e82-4c86-9397-cf8326fa60b1', '6 vites');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('d5eb2906-0520-479d-82b3-50d4b705d808', 'f344fdb7-42e4-46e7-9c66-f015c71c8618', 'Evet');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('d7cbe7ec-a85d-43ec-8eb5-8cce7535882f', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'Ses Sistemi');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('dbeecd3f-0ce3-41f1-8671-64f73f764f6e', 'a5e67957-0e82-4c86-9397-cf8326fa60b1', '4 vites');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('e2ac4757-25e2-484b-9464-0475a22081d8', 'e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', 'Yan Koruma Barları');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('e5bdbf72-36e3-4a05-a81d-49a80d657a6a', 'ca2758c6-1665-4ffd-b48b-58027c881a49', '790cc');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('ea09feb0-3281-4fdf-9c24-161fcf3cd0c2', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'NOS');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('eb8432f2-244e-4006-82ff-1bf444e51614', 'e1d3a3e8-dd43-4abd-b037-a5bf02e03b23', 'Ön Koruma Barı');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('f8d473d6-42e5-4f45-ad71-f20a43e60dbd', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'Kask');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('f93e9fe4-a2e4-43ee-8d2a-33af04a67a1a', '523457ca-29e7-40b5-80e5-a03bb89dcb4c', 'LED Stop');
INSERT INTO metadata_values (id, metadata_type_id, value)
VALUES ('fdd7f7d8-2d09-4560-bedd-9b434074392c', '4881e72b-119e-4768-9c9c-3055b1385f58', '100PS');

---

