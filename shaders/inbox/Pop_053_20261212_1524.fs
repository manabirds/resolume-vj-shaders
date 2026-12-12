/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Pop Candy Gems Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gemScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.9, 1.0, 1.0] },
    { "NAME": "sparkleIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bounceHeight", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
// Exact 2D Heart SDF
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  return sqrt(max(dot(p - vec2(0.0, 1.00), p - vec2(0.0, 1.00)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

// 4-point Diamond sparkle
float sdSparkle(vec2 p, float size) {
  vec2 q = abs(p);
  return (q.x + q.y) - size;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Perfectly seamless 8.0-second loop
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;
  float beatBounce = pow(sin(phase * 3.14159265), 2.0) * bounceHeight + audioBass * 0.15;

  vec3 col = vec3(0.0);

  // 1. Center Big Glossy Candy Heart
  vec2 heartUV = uv / gemScale;
  heartUV.y -= 0.1 + beatBounce * 0.4;
  // Invert Y and offset for heart coordinate
  vec2 pHeart = vec2(heartUV.x, -heartUV.y + 0.3) * 2.2;
  float dH = sdHeart(pHeart);
  
  if (dH < 0.0) {
    // 2.5D lighting on heart
    vec2 n2 = vec2(dH - sdHeart(pHeart + vec2(0.02, 0.0)), dH - sdHeart(pHeart + vec2(0.0, 0.02)));
    vec3 n = normalize(vec3(n2, 0.3));
    vec3 lightDir = normalize(vec3(-0.4, 0.6, 0.7));
    float diff = max(dot(n, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0);
    float rim = pow(1.0 - max(n.z, 0.0), 3.0);
    
    vec3 candyCol = mix(primaryColor.rgb, secondaryColor.rgb, clamp(heartUV.y * 1.5 + 0.5, 0.0, 1.0));
    col = candyCol * (0.4 + diff * 0.6) + vec3(1.0) * spec * 0.85 + candyCol * rim * 0.7;
  } else {
    // Neon rim glow around heart
    col += primaryColor.rgb * (0.015 / (dH * 3.0 + 0.02));
  }

  // 2. Orbiting 4-point Sparkles & Mini Stars
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float orbitA = loopAngle + fi * (6.2831853 / 6.0);
    float orbitR = 0.55 + 0.15 * sin(loopAngle * 2.0 + fi);
    vec2 spPos = vec2(cos(orbitA), sin(orbitA) * 0.65) * orbitR;
    vec2 spUV = uv - spPos;
    
    // Rotate sparkle
    float spRot = loopAngle * 2.0 + fi;
    mat2 rMat = mat2(cos(spRot), -sin(spRot), sin(spRot), cos(spRot));
    vec2 rotUV = rMat * spUV;
    
    float dSp = sdSparkle(rotUV, 0.06 * (0.8 + 0.3 * sin(fi * 2.0 + loopAngle * 3.0)));
    float spGlow = 0.003 / (abs(dSp) + 0.015);
    vec3 sCol = mix(secondaryColor.rgb, vec3(1.0, 0.9, 0.3), mod(fi, 2.0));
    col += sCol * spGlow * sparkleIntensity;
  }

  // Hue shift transformation
  if (hueShift > 0.01) {
    float a = hueShift * 6.2831853;
    mat3 rotHue = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                  cos(a) * mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) +
                  sin(a) * mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203);
    col = clamp(rotHue * col, 0.0, 2.0);
  }

  // Layer 3 overlay alpha rule (Rule #10)
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
