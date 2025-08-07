#!/usr/bin/bash
kubectl delete -f identity/development/deploy.yaml
kubectl delete -f identity/development/configmap.yaml
kubectl delete -f identity/development/service.yaml
kubectl delete -f identity/development/ingress.yaml
kubectl delete -f namespaces/development.yaml