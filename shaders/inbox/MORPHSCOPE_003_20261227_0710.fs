/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Envelope-triggered CRT vector oscilloscope ring morphing between a circle and curved N-point star across 3D perspective wireframe echo rails with rotating camera and vertex hotspots around a dark logo safe zone. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(vec3 col) {
  return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

mat3 camRotation(float yaw, float pitch) {
  float cy = cos(yaw), sy = sin(yaw);
  float cx = cos(pitch), sx = sin(pitch);
  return mat3(
    cy, 0.0, sy,
    sx * sy, cx, -sx * cy,
    -cx * sy, sx, cx * cy
  );
}

float morphStarRadius(float theta, float pts, float morphAmt, float baseR) {
  float starWave = cos(theta * pts);
  float curvedStar = 1.0 + 0.28 * starWave + 0.08 * cos(theta * pts * 2.0);
  return baseR * mix(1.0, curvedStar, clamp(morphAmt, 0.0, 1.25));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  float loopAngle = mod(TIME * uSpeed, 8.0) * (TAU / 8.0);
  float pts = floor(uPoints + 0.5);
  float morphLive = clamp(uMorph + 0.38 * bass - 0.18 * med, 0.0, 1.2);

  mat3 cam = camRotation(0.28 * sin(loopAngle), 0.22 * cos(loopAngle));
  vec3 amberGold = vec3(1.0, 0.702, 0.278);
  vec3 electricCyan = vec3(0.133, 0.827, 0.933);

  vec3 accum = vec3(0.0);
  const int ECHOES = 5;
  for (int i = 0; i < ECHOES; i++) {
    float fi = float(i);
    float zOff = (fi - 2.0) * 0.24;
    vec3 ray = cam * normalize(vec3(uv, 1.65));
    float tPlane = (1.65 + zOff) / max(ray.z, 0.25);
    vec2 p3 = ray.xy * tPlane;

    float rLocal = length(p3);
    float theta = atan(p3.y, p3.x) + loopAngle * (0.5 + 0.15 * fi) + med * 0.4;
    float baseR = (uCenterGap + 0.17) * (1.0 + 0.12 * bass);
    float targetR = morphStarRadius(theta, pts, morphLive, baseR);

    float distTrace = abs(rLocal - targetR);
    float fw = max(fwidth(distTrace), 0.0025);
    float beam = exp(-distTrace / fw * 0.85) + 0.28 * exp(-distTrace * 30.0) * uGlow;

    float railSector = abs(mod(theta, TAU / pts) - 0.5 * (TAU / pts));
    float railGlow = exp(-railSector * 22.0) * smoothstep(baseR * 0.65, baseR * 1.15, rLocal);
    float tipHotspot = exp(-length(vec2(distTrace, railSector * targetR)) * 26.0) * (0.45 + 0.95 * high);

    float depthFade = exp(-fi * 0.36);
    vec3 traceCol = mix(amberGold, electricCyan, fi / float(ECHOES - 1));
    accum += traceCol * (beam + railGlow * 0.45) * depthFade + amberGold * tipHotspot * depthFade;
  }

  float screenR = length(uv);
  float centerSafe = smoothstep(uCenterGap - 0.015, uCenterGap + 0.045, screenR);
  vec3 col = accum * centerSafe;
  col = (1.0 - exp(-col * 1.3));
  col = acesApprox(col * 1.45);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = layer3Alpha(col) * step(uCenterGap * 0.82, screenR);
  gl_FragColor = vec4(col, alpha);
}
