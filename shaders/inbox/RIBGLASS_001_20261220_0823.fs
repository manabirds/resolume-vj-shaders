/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4] Vertical Ribbed Fluted Glass Refraction",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

vec3 pal(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
  vec2 tCycle = vec2(cos(t), sin(t));

  float ribCoord = uv.x * uRibs;
  float ribCenter = fract(ribCoord) - 0.5;
  float ribNormal = ribCenter * 2.0;
  float lensOffset = ribNormal * sqrt(max(0.0, 1.0 - ribNormal * ribNormal * 0.7)) * uRefraction;

  float audioBoost = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5) * 0.5;
  vec2 flowUV = uv + vec2(lensOffset, 0.0);
  
  float f = sin(flowUV.x * 3.0 + tCycle.x * 2.0) + cos(flowUV.y * 3.5 + tCycle.y * 2.0);
  f += 0.5 * sin(flowUV.x * 6.0 - flowUV.y * 5.0 + tCycle.x);

  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0) * uIridescence;
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;

  vec3 col;
  col.r = pal(f * 0.35 + lensOffset * 0.2 + 0.00, a, b, c, d).r;
  col.g = pal(f * 0.35 + 0.05, a, b, c, d).g;
  col.b = pal(f * 0.35 - lensOffset * 0.2 + 0.10, a, b, c, d).b;

  float spec = pow(max(0.0, 1.0 - abs(ribNormal)), 8.0) * 0.7;
  col += vec3(spec) * (1.0 + audioBoost);
  col *= (0.7 + glowIntensity * 0.3);

  gl_FragColor = vec4(col, 1.0);
}
