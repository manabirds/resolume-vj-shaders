/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A whisper-thin raymarched gyroid minimal-surface membrane drifts silently around the viewer in pitch-black space, exposing sinuous hollow arches defined solely by sharp translucent Fresnel rim illumination.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 },
    { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.65 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define TWO_PI 6.28318530718

float mapGyroid(vec3 p, float thick) {
  vec3 q = p * 1.5;
  float g = abs(dot(sin(q), cos(q.yzx))) - thick;
  return g * 0.35;
}

vec3 calcNormal(vec3 p, float thick) {
  float e = 0.003;
  return normalize(vec3(
    mapGyroid(p + vec3(e, 0.0, 0.0), thick) - mapGyroid(p - vec3(e, 0.0, 0.0), thick),
    mapGyroid(p + vec3(0.0, e, 0.0), thick) - mapGyroid(p - vec3(0.0, e, 0.0), thick),
    mapGyroid(p + vec3(0.0, 0.0, e), thick) - mapGyroid(p - vec3(0.0, 0.0, e), thick)
  ));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
  float beatBoost = pow(clamp(sin(t * 2.0) * 0.5 + 0.5, 0.0, 1.0), 3.0) * uAudioGain;

  vec3 ro = vec3(t * 0.8, t * 0.5, t * 1.2);
  vec3 rd = normalize(vec3(uv, 1.2));

  float curThick = (uThickness + 0.04 * beatBoost) * 0.7;
  float dist = 0.0;
  vec3 hitP = ro;
  float hit = 0.0;

  for (int i = 0; i < 48; i++) {
    hitP = ro + rd * dist;
    float d = mapGyroid(hitP * uScale, curThick);
    if (d < 0.002) {
      hit = 1.0;
      break;
    }
    dist += d;
    if (dist > 7.0) break;
  }

  vec3 col = vec3(0.0);
  if (hit > 0.5) {
    vec3 n = calcNormal(hitP * uScale, curThick);
    float fresnel = pow(1.0 - abs(dot(rd, n)), 3.5);
    float depthFade = clamp(1.0 - dist / 6.0, 0.0, 1.0);
    vec3 rimCol = mix(vec3(0.1, 0.75, 1.0), vec3(0.9, 0.2, 0.7), sin(hitP.z * 0.8) * 0.5 + 0.5);
    col = rimCol * fresnel * uGlow * depthFade * (1.2 + 0.8 * beatBoost);
  }

  if (uCenterGap > 0.01) {
    col *= smoothstep(uCenterGap, uCenterGap + 0.15, length(uv));
  }

  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
