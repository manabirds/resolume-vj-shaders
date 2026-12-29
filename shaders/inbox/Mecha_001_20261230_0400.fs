/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brushed titanium interlocking reactor plates slide with specular anisotropic highlights and core glow.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.4, 8.0) / 8.0 * 6.2831853;
  float bass = shapeAudio(audioBass + uAudioLow);

  vec2 p = uv * uScale;
  float d = sin(p.x * 4.0 + sin(t)) * cos(p.y * 4.0 - cos(t));

  vec3 normal = normalize(vec3(d, cos(p.x), 1.0));
  vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);

  vec3 col = vec3(0.1, 0.2, 0.3) * diff + vec3(0.8, 0.9, 1.0) * spec;
  float core = smoothstep(0.6, 0.0, length(uv));
  col += vec3(0.0, 0.6, 1.0) * core * (1.0 + bass * 3.0) * uGlow;

  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
