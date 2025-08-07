#!/usr/bin/bash
kubectl apply -f namespaces/monitoring.yaml
kubectl apply -f monitoring/clusterRole.yaml
kubectl apply -f monitoring/configmap.yaml
kubectl apply -f monitoring/prometheus-deployment.yaml
kubectl apply -f monitoring/service.yaml
kubectl apply -f monitoring/kube-state-metrics/
kubectl apply -f monitoring/grafana/


#https://devopscube.com/alert-manager-kubernetes-guide/