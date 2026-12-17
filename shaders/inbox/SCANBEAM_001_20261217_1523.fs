/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sweeping Laser Scan Beams for Layer 3 LED Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

vec3 acesTonemap(vec3 x) {
  float a = 2.51;
  float b = 0.03;
  float c = 2.43;
  float d = 0.59;
  float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;

  float audioReact = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  vec3 accumColor = vec3(0.0);
  vec2 origin = vec2(0.0, -0.6);

  int count = int(uBeamCount);
  for (int i = 0; i < 16; i++) {
    if (i >= count) break;
    float fi = float(i);
    float offset = (fi - float(count - 1) * 0.5) * (uSpread / max(float(count), 1.0));
    float sweep = sin(tLoop + fi * 0.785398) * 0.35 + offset;
    
    vec2 dir = normalize(vec2(sweep, 1.0));
    vec2 p = uv - origin;
    float proj = dot(p, dir);
    vec2 perp = p - dir * max(proj, 0.0);
    float d = length(perp);

    float core = exp(-d * uSharpness * 6.0);
    float glow = exp(-d * (uSharpness * 0.7)) * 0.45;
    float beamIntensity = (core * 2.2 + glow) * smoothstep(-0.2, 0.4, proj);

    vec3 beamColor = mix(vec3(0.0, 0.95, 1.0), vec3(1.0, 0.1, 0.6), fract(fi * 0.35));
    accumColor += beamColor * (beamIntensity * (1.0 + audioReact * 1.5));
  }

  if (hueShift > 0.001) {
    float ang = hueShift * 6.2831853;
    mat2 hrot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    accumColor.rb = hrot * accumColor.rb;
    accumColor = abs(accumColor);
  }

  vec3 col = acesTonemap(accumColor);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
