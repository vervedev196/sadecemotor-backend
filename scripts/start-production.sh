#!/usr/bin/bash
kubectl apply -f namespaces/production.yaml
kubectl apply -f identity/production/configmap.yaml
kubectl apply -f identity/production/deploy.yaml
kubectl apply -f identity/production/service.yaml
kubectl apply -f identity/production/ingress.yaml