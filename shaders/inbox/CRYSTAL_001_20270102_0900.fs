/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Intersecting 3D crystal spires split internal light beams through razor-sharp refractive facets, igniting chromatic dispersion gradients and pinpoint diamond glints across the entire frame.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float kifsFacet(vec2 p, float t, out vec3 normal) {
  float s = 1.0;
  for (int i = 0; i < 4; i++) {
    p = abs(p) - 0.25;
    float ang = t * 0.3 + float(i) * 0.785398;
    mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    p = rot * p;
    s *= 1.45;
  }
  normal = normalize(vec3(p * s, 1.0));
  return length(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float treble = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  vec3 lightDir = normalize(vec3(cos(t * 1.5), sin(t), 0.7));

  // Spectral 3-channel dispersion loop
  for (int c = 0; c < 3; c++) {
    float dispOffset = (float(c) - 1.0) * uDispersion;
    vec2 dUV = uv * (uScale + dispOffset);
    vec3 norm;
    float fDist = kifsFacet(dUV, t, norm);

    float diff = max(dot(norm, lightDir), 0.0);
    vec3 halfV = normalize(lightDir + vec3(0.0, 0.0, 1.0));
    float spec = pow(max(dot(norm, halfV), 0.0), 64.0) * uSparkle;
    float interiorCaustic = sin(fDist * 25.0 + t * 4.0) * 0.5 + 0.5;

    float channelVal = diff * 0.4 + spec * (1.2 + treble * 1.8) + interiorCaustic * 0.35;
    if (c == 0) col.r = channelVal * 0.85;
    if (c == 1) col.g = channelVal * 0.65;
    if (c == 2) col.b = channelVal * 1.25;
  }

  // Rich jewel background grading
  vec3 sapphire = vec3(0.02, 0.05, 0.25);
  col += sapphire * (1.0 - length(uv) * 0.6);

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
