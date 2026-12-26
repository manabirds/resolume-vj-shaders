/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Fast-moving liquid mercury blobs warp continuously with analytical surface normals reflecting high-contrast environment maps.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float noise(vec2 p) { return sin(p.x * 4.0) * cos(p.y * 4.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;
  p += vec2(sin(t + p.y), cos(t - p.x)) * 0.5;
  float h = noise(p) + 0.5 * noise(p * 2.0);
  vec3 normal = normalize(vec3(noise(p + vec2(0.01, 0.0)) - noise(p - vec2(0.01, 0.0)), noise(p + vec2(0.0, 0.01)) - noise(p - vec2(0.0, 0.01)), 0.2));
  vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
  float diff = max(dot(normal, lightDir), 0.0);
  vec3 refl = reflect(vec3(0,0,-1), normal);
  vec3 col = vec3(0.8, 0.85, 0.9) * diff + vec3(0.2, 0.5, 0.9) * pow(max(dot(refl, lightDir), 0.0), 16.0);
  col *= uGlow * (1.0 + uAudioBass * 0.5);
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
