/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A gossamer triply periodic gyroid minimal-surface membrane turns gracefully in pitch-black space, illuminated solely along its translucent grazing tangent rims.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5 },
    { "NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.65 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const int MAX_STEPS = 52;
const float HIT_EPSILON = 0.002;

float mapGyroid(vec3 p, float scale, float th, float t) {
  vec3 q = p * scale + vec3(sin(t * 0.7), cos(t * 0.5), t * 0.4);
  float g = dot(sin(q), cos(q.yzx));
  return (abs(g) - th) / scale;
}

vec3 calcNormal(vec3 p, float scale, float th, float t) {
  vec2 e = vec2(0.003, 0.0);
  return normalize(vec3(
    mapGyroid(p + e.xyy, scale, th, t) - mapGyroid(p - e.xyy, scale, th, t),
    mapGyroid(p + e.yxy, scale, th, t) - mapGyroid(p - e.yxy, scale, th, t),
    mapGyroid(p + e.yyx, scale, th, t) - mapGyroid(p - e.yyx, scale, th, t)
  ));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float dynamicTh = uThickness * (1.0 + bass * 0.35);
  
  // Orbiting camera setup
  vec3 ro = vec3(2.8 * cos(t * 0.4), 1.2 * sin(t * 0.3), 2.8 * sin(t * 0.4));
  vec3 ta = vec3(0.0, 0.0, 0.0);
  vec3 ww = normalize(ta - ro);
  vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
  vec3 vv = cross(uu, ww);
  vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.6 * ww);
  
  float dist = 0.0;
  float hitD = -1.0;
  for (int i = 0; i < MAX_STEPS; i++) {
    vec3 p = ro + rd * dist;
    float d = mapGyroid(p, uScale, dynamicTh, t);
    if (d < HIT_EPSILON) {
      hitD = dist;
      break;
    }
    dist += d * 0.65;
    if (dist > 6.0) break;
  }
  
  vec3 col = vec3(0.0);
  if (hitD > 0.0) {
    vec3 pos = ro + rd * hitD;
    vec3 nor = calcNormal(pos, uScale, dynamicTh, t);
    
    // Grazing Fresnel rim highlight
    float fresnel = pow(1.0 - max(dot(-rd, nor), 0.0), 2.8);
    vec3 rimCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.65, 0.25, 1.0), 0.5 + 0.5 * sin(pos.y * 3.0 + t));
    rimCol = mix(rimCol, vec3(1.0, 1.0, 1.0), fresnel * 0.6);
    
    float atten = exp(-hitD * 0.55);
    col = rimCol * fresnel * atten * (uGlow + bass * 1.5);
  }
  
  // Center logo sanctuary protection if enabled
  if (uCenterGap > 0.0) {
    col *= smoothstep(uCenterGap * 0.7, uCenterGap, length(uv));
  }
  
  // Anti-whiteout Reinhard tonemap & black floor alpha
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
