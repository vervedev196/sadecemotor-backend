#!/usr/bin/bash
kubectl delete -f identity/production/deploy.yaml
kubectl delete -f identity/production/configmap.yaml
kubectl delete -f identity/production/service.yaml
kubectl delete -f identity/production/ingress.yaml
kubectl delete -f namespaces/production.yaml