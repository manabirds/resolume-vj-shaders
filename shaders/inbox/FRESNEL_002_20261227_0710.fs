/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "FRESNEL: Stepped concentric Fresnel lighthouse optical lens rings with 2.5D analytical normals, orbiting point light speculars, RGB dispersion, and center-safe DJ logo protection. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
  float a = 2.51;
  float b = 0.03;
  float c = 2.43;
  float d = 0.59;
  float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float layer3Alpha(inout vec3 col) {
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop8 = TIME * 0.78539816339;
  float tSweep = TIME * uSweepSpeed;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  float gap = max(uCenterGap, 0.35);
  float r = length(uv);
  float centerMask = smoothstep(gap - 0.02, gap + 0.045, r);
  float outerFade = smoothstep(0.95, 0.58, r);

  vec2 radDir = uv / max(r, 1e-5);
  vec2 tanDir = vec2(-radDir.y, radDir.x);
  float theta = atan(uv.y, uv.x + 1e-6);

  float ringCoord = (r - gap) * uRingDensity - bass * 0.55;
  float saw = fract(ringCoord);
  float ringId = floor(ringCoord);

  float notchWave = cos(theta * 8.0 + ringId * 1.37 + loop8);
  float notchMask = smoothstep(-0.35, 0.45, notchWave);
  float dH_dr = uRingDensity * (0.85 - 6.0 * exp(-abs(saw - 0.94) * 32.0)) * 0.09;
  float dH_dt = -8.0 * sin(theta * 8.0 + ringId * 1.37 + loop8) * 0.025;
  vec2 grad2D = radDir * dH_dr + tanDir * dH_dt;
  vec3 N = normalize(vec3(-grad2D.x, -grad2D.y, 1.0));

  vec3 lightPos = vec3(0.68 * cos(loop8 + tSweep), 0.68 * sin(loop8 + tSweep), 0.52);
  vec3 L = normalize(lightPos - vec3(uv, 0.0));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 H = normalize(L + V);

  float spec = pow(max(dot(N, H), 0.0), 42.0);
  float fresnel = pow(clamp(1.0 - max(dot(N, V), 0.0), 0.0, 1.0), 2.8);

  float dRim = min(saw, 1.0 - saw);
  float aaRim = max(fwidth(ringCoord), 0.015);
  float rimSharp = smoothstep(0.08 + aaRim, 0.0, dRim);

  float disp = uDispersion * (0.55 + 1.25 * high);
  float rimR = smoothstep(0.09 + aaRim, 0.0, abs(fract(ringCoord + disp * 0.09) - 0.94));
  float rimG = smoothstep(0.09 + aaRim, 0.0, abs(fract(ringCoord) - 0.94));
  float rimB = smoothstep(0.09 + aaRim, 0.0, abs(fract(ringCoord - disp * 0.09) - 0.94));
  vec3 dispEdge = vec3(rimR, rimG, rimB);

  float beamAccum = 0.0;
  const int ARCS = 6;
  for (int i = 0; i < ARCS; i++) {
    float fi = float(i);
    float arcAng = loop8 * (1.0 + mod(fi, 2.0)) + tSweep * 0.6 + med * 1.8 + fi * 1.04719755;
    float dAng = abs(atan(sin(theta - arcAng), cos(theta - arcAng)));
    beamAccum += pow(max(1.0 - dAng / 0.55, 0.0), 3.0) * (0.5 + 0.5 * cos(fi * 1.4 + ringId));
  }

  vec3 glassCol = mix(vec3(0.08, 0.55, 0.95), vec3(0.95, 0.65, 0.25), fresnel);
  vec3 col = glassCol * (fresnel * 0.85 + spec * 1.45) * notchMask;
  col += dispEdge * (0.55 + 0.75 * uGlow) * (0.45 + 0.55 * beamAccum);
  col += vec3(0.35, 0.88, 1.0) * rimSharp * beamAccum * 0.65;
  col *= centerMask * outerFade;

  col = mix((1.0 - exp(-col * 1.3)), acesApprox(col), 0.35);
  col = (1.0 - exp(-col * 1.3));
  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
