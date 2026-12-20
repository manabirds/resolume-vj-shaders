/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sci-Fi Mechanical Reactor Core [Layer4 / Main Visual]",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uCoreGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uGearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 6.28 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float mapGear(vec2 p, float r, float teeth, float rotSpeed) {
  float a = atan(p.y, p.x) + mod(TIME * rotSpeed, 8.0) * 0.785398;
  float l = length(p);
  float tooth = sin(a * teeth) * 0.035;
  return abs(l - r + tooth) - 0.04;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y) / uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float beat = shapeAudio(uAudioLow);

  float d1 = mapGear(uv, 0.42, uGearTeeth, 0.6);
  float d2 = mapGear(uv, 0.65, uGearTeeth * 1.5, -0.4);
  float rCore = length(uv);

  vec2 e = vec2(0.003, 0.0);
  float nx1 = mapGear(uv + e.xy, 0.42, uGearTeeth, 0.6) - mapGear(uv - e.xy, 0.42, uGearTeeth, 0.6);
  float ny1 = mapGear(uv + e.yx, 0.42, uGearTeeth, 0.6) - mapGear(uv - e.yx, 0.42, uGearTeeth, 0.6);
  vec3 n1 = normalize(vec3(nx1, ny1, 0.04));

  vec3 lightDir = normalize(vec3(cos(uLightAngle + t * 0.5), sin(uLightAngle + t * 0.5), 0.7));
  float diff = max(dot(n1, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n1), vec3(0,0,1)), 0.0), 16.0);

  vec3 metal = vec3(0.15, 0.18, 0.22) + vec3(0.6, 0.7, 0.8) * diff * 0.7 + vec3(1.0) * spec;
  vec3 col = vec3(0.03, 0.04, 0.06);

  if (d1 < 0.0) col = metal;
  if (d2 < 0.0) col = metal * 0.85;

  float rim = smoothstep(0.015, 0.0, abs(d1)) + smoothstep(0.015, 0.0, abs(d2));
  col += vec3(0.0, 0.85, 1.0) * rim * 1.2;

  float core = 0.05 / max(rCore, 0.02) * (uCoreGlow + beat * 2.0);
  col += mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.4, 0.1), clamp(beat * 1.5, 0.0, 1.0)) * core;

  float reticleAng = atan(uv.y, uv.x);
  float reticle = smoothstep(0.02, 0.0, abs(fract(reticleAng * 1.2732 - t * 0.4) - 0.5) - 0.48);
  col += vec3(0.2, 0.9, 0.8) * reticle * smoothstep(0.7, 0.3, rCore) * 0.5;

  gl_FragColor = vec4(col, 1.0);
}
