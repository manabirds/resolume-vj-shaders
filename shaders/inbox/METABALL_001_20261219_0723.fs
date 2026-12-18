/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 chromePalette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.55);
  vec3 b = vec3(0.5, 0.5, 0.45);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float audio = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float phi = 0.0;
  vec2 grad = vec2(0.0);
  int maxBlobs = int(uBlobCount + 0.5);
  
  for (int i = 0; i < 10; i++) {
    if (i >= maxBlobs) break;
    float fi = float(i);
    float a = t * (0.8 + fi * 0.15) + fi * 1.35;
    float rad = 0.35 + 0.12 * sin(fi * 2.3 + t);
    vec2 center = vec2(cos(a), sin(a * 1.2)) * rad;
    vec2 d = uv - center;
    float d2 = dot(d, d) + 0.002;
    float r = (0.13 + 0.04 * cos(fi * 3.1)) * (1.0 + audio * 0.35);
    float r2 = r * r;
    float inv = r2 / d2;
    phi += inv;
    grad -= 2.0 * r2 * d / (d2 * d2);
  }
  
  float edge = 1.0;
  float field = phi - edge;
  vec3 col = vec3(0.0);
  
  if (field > -0.2) {
    vec3 N = normalize(vec3(grad, uSmoothness * 12.0));
    vec3 I = vec3(0.0, 0.0, -1.0);
    vec3 R = reflect(I, N);
    
    float fresnel = pow(1.0 - max(dot(N, -I), 0.0), 2.8);
    float env = 0.5 + 0.5 * dot(R.xy, vec2(0.707, 0.707));
    env = pow(env, uChromeContrast);
    
    vec3 base = chromePalette(env + R.z * 0.4);
    vec3 neonRim = vec3(0.05, 0.95, 1.0) * fresnel * (1.5 + audio * 2.0);
    neonRim += vec3(0.9, 0.1, 0.8) * pow(fresnel, 4.0);
    
    col = mix(vec3(0.02), base + neonRim, smoothstep(-0.05, 0.15, field));
  }
  
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
