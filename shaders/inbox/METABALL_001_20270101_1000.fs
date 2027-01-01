/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer4 / Main Visual] Glossy chrome metaball orbs drift, stretch, and pinch seamlessly across the full frame via smooth-minimum potential fields, showcasing crisp analytical surface normals, razor studio catchlights, and electric dual-hue neon rims.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 0.35;
  
  float totalPhi = 0.0;
  vec2 grad = vec2(0.0);
  
  const int MAX_BLOBS = 10;
  int activeBlobs = int(clamp(uBlobCount + 0.5, 3.0, 10.0));
  
  for (int i = 0; i < MAX_BLOBS; i++) {
    if (i >= activeBlobs) continue;
    float fi = float(i);
    float ang = t * (0.8 + fi * 0.15) + fi * 1.047;
    float rad = 0.28 + 0.12 * sin(t * 0.7 + fi * 2.1);
    vec2 center = vec2(cos(ang), sin(ang * 1.2)) * rad;
    
    vec2 d = uv - center;
    float r2 = dot(d, d) + 0.008;
    float radiusWeight = (0.045 + 0.02 * sin(fi * 1.5)) * (1.0 + kick);
    
    float phi = radiusWeight / r2;
    totalPhi += phi;
    grad += (-2.0 * radiusWeight / (r2 * r2)) * d;
  }
  
  float iso = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, totalPhi);
  
  // Analytical normal
  vec3 normal = normalize(vec3(grad * 0.08, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 ref = reflect(-viewDir, normal);
  
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
  float studioLight = pow(max(0.0, dot(ref, normalize(vec3(0.6, 0.8, 0.9)))), 32.0);
  
  vec3 chrome = vec3(0.75, 0.8, 0.88) * (0.3 + 0.7 * pow(ref.y * 0.5 + 0.5, uChromeContrast));
  vec3 neonRim = mix(vec3(0.1, 0.9, 1.0), vec3(0.9, 0.2, 0.8), ref.x * 0.5 + 0.5) * fresnel * 2.5;
  
  vec3 blobColor = chrome + vec3(studioLight * 2.5) + neonRim;
  vec3 col = mix(vec3(0.02, 0.02, 0.04), blobColor, iso);
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
