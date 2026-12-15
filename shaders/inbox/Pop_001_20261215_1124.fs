/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "shapeSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "candyPink", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] },
    { "NAME": "candyYellow", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
mat2 rot2D(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

// Exact Heart SDF
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

// 4-Point Sparkle Diamond SDF
float sdDiamond(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.7071;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float timeAng = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bassKick = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec3 col = vec3(0.02, 0.01, 0.04); // Deep night violet background

  // Orbiting Floating Candy Hearts & Stars
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float orbitAng = timeAng * 0.6 + fi * (6.2831853 / 6.0);
    float radius = 0.38 + 0.06 * sin(timeAng + fi);
    vec2 pos = vec2(cos(orbitAng), sin(orbitAng)) * radius;
    vec2 localUV = uv - pos;
    localUV = rot2D(sin(timeAng + fi) * 0.4) * localUV;

    float dHeart = sdHeart(localUV * 3.5 / shapeSize);
    float heartMask = smoothstep(0.02, 0.0, dHeart);

    // 2.5D Glossy Candy Shading
    if (heartMask > 0.0) {
      vec3 norm = normalize(vec3(localUV * 4.0, 0.4));
      vec3 light = normalize(vec3(0.3, 0.6, 0.8));
      float diff = max(dot(norm, light), 0.0);
      float spec = pow(max(dot(reflect(-light, norm), vec3(0.0, 0.0, 1.0)), 0.0), 30.0) * candyGloss;
      vec3 heartCol = mix(candyPink.rgb, candyYellow.rgb, 0.5 + 0.5 * sin(fi + hueShift * 6.2831853));
      col += (heartCol * (0.5 + diff * 0.5) + spec) * heartMask;
    }
  }

  // Central Pulsing Big Candy Star
  vec2 centerUV = rot2D(timeAng * 0.25) * uv;
  float dCenter = sdDiamond(centerUV, (0.2 + bassKick * 0.08) * shapeSize);
  float centerMask = smoothstep(0.02, 0.0, dCenter);
  
  if (centerMask > 0.0) {
    vec3 cNorm = normalize(vec3(centerUV * 3.0, 0.3));
    float cDiff = max(dot(cNorm, normalize(vec3(0.4, 0.5, 0.8))), 0.0);
    float cSpec = pow(max(dot(reflect(-vec3(0.4, 0.5, 0.8), cNorm), vec3(0.0, 0.0, 1.0)), 0.0), 20.0) * candyGloss;
    col += (candyYellow.rgb * (0.6 + cDiff * 0.4) + cSpec) * centerMask;
  }

  // Twinkling Diamond Sparkles
  float sparkle = 0.003 / (abs(sdDiamond(centerUV, 0.3)) + 0.02) * sparkleGlow;
  col += vec3(1.0, 0.95, 0.7) * sparkle * (1.0 + audioHigh * 1.5);

  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
