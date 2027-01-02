/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Branching high-voltage plasma filaments and electric arc discharge veins crackle violently across a pitch-black electrode void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float high = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);

  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float ang = mod(a, 6.2831853 / uSymmetry);
  vec2 p = vec2(cos(ang), sin(ang)) * r;

  float f = 1.0 - abs(sin(p.x * 5.0 + t) * cos(p.y * 5.0 - t));
  float arc = pow(clamp(1.0 - f, 0.0, 1.0), uTightness);

  vec3 col = vec3(0.2, 0.8, 1.0) * arc * (1.0 + high * 3.0);
  col += vec3(0.8, 0.2, 1.0) * (arc * arc) * 0.5;

  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
