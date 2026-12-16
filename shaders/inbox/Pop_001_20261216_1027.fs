/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "popScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.6, 1.0] },
    { "NAME": "starColor", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.2, 1.0] },
    { "NAME": "audioBounce", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p, p), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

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
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBounce * (0.3 + 0.7 * audioBass);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;

  vec3 col = vec3(0.0);

  // Central Bouncing Glossy Heart
  vec2 hUv = uv / popScale;
  hUv.y -= 0.1 * sin(tLoop * 2.0) + beat * 0.12;
  hUv.y += 0.15; // Centering offset
  float hScale = 0.55 + beat * 0.08;
  float dH = sdHeart(hUv / hScale) * hScale;
  
  if (dH < 0.05) {
    vec3 nml = normalize(vec3(-hUv.x, -(hUv.y - 0.1), 0.35));
    vec3 lightDir = normalize(vec3(0.4, 0.8, 0.7));
    float diff = max(dot(nml, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, nml), vec3(0.0, 0.0, 1.0)), 0.0), 24.0);
    float fill = smoothstep(0.0, -0.04, dH);
    col += heartColor.rgb * (0.4 + 0.6 * diff) * fill;
    col += vec3(1.0, 0.9, 0.95) * spec * specularGloss * fill;
  }
  col += heartColor.rgb * (0.015 / (max(abs(dH), 0.001) + 0.02)); // Rim glow

  // Orbiting Pop Stars & Sparkles
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ang = tLoop + fi * 1.570796;
    vec2 sPos = vec2(cos(ang), sin(ang) * 0.65) * (0.65 + 0.08 * sin(tLoop * 3.0 + fi));
    vec2 sUv = uv - sPos;
    
    float sRot = tLoop * 2.0 + fi;
    sUv = mat2(cos(sRot), -sin(sRot), sin(sRot), cos(sRot)) * sUv;
    float dS = sdStar5(sUv, 0.1 + 0.03 * beat, 0.45);
    
    float sGlow = (0.008 * specularGloss) / (max(abs(dS), 0.001) + 0.015);
    col += starColor.rgb * sGlow;
  }

  col = mix(col, col.brg, hueShift);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
