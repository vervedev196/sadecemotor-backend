#!/usr/bin/bash
kubectl apply -f namespaces/development.yaml
kubectl apply -f identity/development/configmap.yaml
kubectl apply -f identity/development/deploy.yaml
kubectl apply -f identity/development/service.yaml
kubectl apply -f identity/development/ingress.yaml