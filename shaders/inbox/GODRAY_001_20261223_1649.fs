/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Volumetric crepuscular god rays and haze",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));

  vec2 lightPos = vec2(uAngle * 1.2, 0.85);
  vec2 d = uv - lightPos;
  float r = length(d);
  float theta = atan(d.y, d.x);

  float rays = sin(theta * uRayDensity + tCirc.x * 2.0) * 0.5 + 0.5;
  rays += sin(theta * (uRayDensity * 2.1) - tCirc.y * 1.5) * 0.25;
  rays = pow(rays * (1.0 / 0.75), 2.5);

  float haze = sin(uv.x * 3.5 + tCirc.y) * cos(uv.y * 3.5 + tCirc.x) * 0.5 + 0.5;
  float decay = 1.0 / (1.0 + r * 1.8 + r * r * 2.2);
  float beam = rays * decay * (1.0 + haze * uHaze);
  beam += shapeAudio(uAudioLow) * 0.6 * decay;

  vec3 col = mix(vec3(0.04, 0.08, 0.35), vec3(0.1, 0.75, 1.0), beam);
  col += vec3(1.0, 0.85, 0.6) * pow(beam, 3.0) * 1.5;
  col += vec3(0.02, 0.03, 0.08) * decay;
  col = col / (col + vec3(0.9));

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
