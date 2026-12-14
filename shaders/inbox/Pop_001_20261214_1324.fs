/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.55, 1.0] },
    { "NAME": "starColor", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.1, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
// Exact Cardioid-style Plump Heart SDF
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

// Crisp 5-pointed star SDF
float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994375, -0.587785252292);
  const vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.35 + 0.65 * audioBass);
  
  vec3 col = vec3(0.0);
  
  // Central Bouncing Glossy Heart
  vec2 hUV = uv / (heartScale * (1.0 + beat * 0.22));
  hUV.y -= 0.15 + sin(loopT) * 0.08;
  hUV.y *= -1.0;
  float dH = sdHeart(hUV * 2.2);
  
  if (dH < 0.0) {
    // 2.5D Spherical normal & candy specular
    vec3 N = normalize(vec3(hUV.x, -hUV.y, sqrt(max(0.01, 0.25 - dH))));
    vec3 L = normalize(vec3(cos(loopT), 0.8, 0.6));
    float spec = pow(max(0.0, dot(N, normalize(L + vec3(0.0, 0.0, 1.0)))), 35.0);
    float rim = pow(1.0 - max(0.0, N.z), 2.5);
    col = heartColor.rgb * (0.55 + 0.45 * N.z) + vec3(1.0) * spec * candyGloss + rim * vec3(1.0, 0.6, 0.8) * 0.6;
  }
  col += heartColor.rgb * smoothstep(0.08, 0.0, abs(dH)) * 0.6 * glowGain;
  
  // Orbiting 5-Point Twinkling Stars
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float aOrb = loopT + fi * 1.5707963;
    vec2 sPos = vec2(cos(aOrb), sin(aOrb) * 0.65) * (0.65 + beat * 0.1);
    vec2 sUV = uv - sPos;
    float rot = -loopT * 2.0 + fi;
    sUV = vec2(sUV.x * cos(rot) - sUV.y * sin(rot), sUV.x * sin(rot) + sUV.y * cos(rot));
    float dS = sdStar5(sUV * 7.0, 0.8, 0.45);
    float starFill = smoothstep(0.05, -0.05, dS);
    float starGlow = 0.02 / (abs(dS) + 0.025);
    col += starColor.rgb * (starFill + starGlow * 0.7) * (0.8 + audioHigh * 0.6);
  }
  
  // Layer 3 Max-channel Alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
