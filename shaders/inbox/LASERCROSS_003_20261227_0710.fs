/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisscrossing stage laser beams from symmetrical emitters with 2.5D analytical SDF surface normals, orbiting 3D point light, Fresnel rim highlights, and additive intersection nodes.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.012, "MIN": 0.003, "MAX": 0.04 },
    { "NAME": "uEmitterSpread", "TYPE": "float", "DEFAULT": 0.72, "MIN": 0.25, "MAX": 1.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float TAU = 6.28318530718;

float rayDistAndGrad(vec2 p, vec2 origin, vec2 dir, out vec2 n2d, out float along) {
  vec2 q = p - origin;
  along = dot(q, dir);
  float clampedAlong = max(along, 0.0);
  vec2 closest = origin + dir * clampedAlong;
  vec2 diff = p - closest;
  float dist = length(diff);
  n2d = diff / max(dist, 1e-5);
  return dist;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = vec2(abs(uv.x), uv.y) / uScale;

  float lowEnv  = max(pow(clamp(uAudioLow,  0.0, 1.0), 2.5), pow(clamp(audioBass, 0.0, 1.0), 2.5));
  float midEnv  = max(pow(clamp(uAudioMid,  0.0, 1.0), 2.5), pow(clamp(audioMed,  0.0, 1.0), 2.5));
  float highEnv = max(pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), pow(clamp(audioHigh, 0.0, 1.0), 2.5));

  float tLoop = TIME * (TAU / 8.0) * uSpeed;
  vec3 lightPos = vec3(0.68 * cos(tLoop), 0.45 * sin(tLoop * 2.0), 0.72);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);

  const int NUM_BEAMS = 6;
  vec3 col = vec3(0.0);
  float bw = uBeamWidth * (1.0 + 0.5 * lowEnv);

  for (int i = 0; i < NUM_BEAMS; i++) {
    float fi = float(i) / float(NUM_BEAMS - 1);
    float emY = (fi - 0.5) * 0.88;
    vec2 origin = vec2(uEmitterSpread, emY);

    float sweep = uSweepAmp * sin(tLoop + fi * 2.8 + midEnv * 0.9);
    float baseAngle = 3.14159 - emY * 0.65 + sweep;
    vec2 dir = normalize(vec2(cos(baseAngle), sin(baseAngle)));

    vec2 grad2;
    float along;
    float d = rayDistAndGrad(p, origin, dir, grad2, along);
    float fw = max(fwidth(d), 0.0014);

    float core = smoothstep(bw + fw, max(0.0, bw * 0.2 - fw), d);
    float halo = 0.35 * exp(-d / max(bw * 2.2, 0.006));

    float nz = sqrt(max(0.0, 1.0 - clamp(d / max(bw * 3.0, 0.01), 0.0, 1.0)));
    vec3 nrm = normalize(vec3(grad2 * (1.0 - nz * 0.45), max(nz, 0.15)));
    vec3 lDir = normalize(lightPos - vec3(p, 0.0));
    vec3 hVec = normalize(lDir + viewDir);
    float spec = pow(max(dot(nrm, hVec), 0.0), 28.0);
    float fresnel = pow(1.0 - clamp(dot(nrm, viewDir), 0.0, 1.0), 2.5);

    float emPod = exp(-length(p - origin) * 42.0) * (0.6 + 0.8 * lowEnv);
    float atten = exp(-max(along, 0.0) * 0.38);

    vec3 beamTint = mix(vec3(0.08, 0.86, 1.0), vec3(0.24, 0.32, 0.98), mod(float(i), 2.0) * 0.55);
    beamTint = mix(beamTint, vec3(0.92, 0.20, 0.96), 0.5 + 0.5 * sin(fi * 4.2 + tLoop));

    vec3 beamCol = beamTint * (core * 1.15 + halo) * (1.0 + 0.55 * fresnel);
    beamCol += vec3(0.96, 0.99, 1.0) * (spec * core * 0.85 + emPod);
    col += beamCol * atten * (0.8 + 0.85 * lowEnv + 0.55 * highEnv);
  }

  col *= (0.45 + 0.65 * uGlow);
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
