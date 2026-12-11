/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bouncePulse", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float heartSDF(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355339;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float star4SDF(vec2 p) {
  p = abs(p);
  return (p.x + p.y) * 0.70710678 - 0.12;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = loopTime * 6.2831853;
  
  float bounce = abs(sin(loopTheta * 2.0)) * 0.08 * bouncePulse + audioBass * 0.06;
  vec2 heartUV = (uv - vec2(0.0, -0.05 + bounce)) / (scale * 0.55);
  heartUV.y = -heartUV.y;
  
  float dHeart = heartSDF(heartUV);
  
  vec2 e = vec2(0.01, 0.0);
  vec3 norm = normalize(vec3(heartSDF(heartUV + e.xy) - heartSDF(heartUV - e.xy), heartSDF(heartUV + e.yx) - heartSDF(heartUV - e.yx), 0.25));
  vec3 lightDir = normalize(vec3(-0.4, 0.6, 0.8));
  float diff = max(dot(norm, lightDir), 0.0);
  vec3 halfV = normalize(lightDir + vec3(0.0, 0.0, 1.0));
  float spec = pow(max(dot(norm, halfV), 0.0), 32.0) * candyGloss;
  
  float heartMask = smoothstep(0.02, -0.02, dHeart);
  vec3 candyRGB = hsv2rgb(vec3(fract(candyColor.r + hueShift), 0.8, 1.0));
  vec3 heartCol = candyRGB * (diff * 0.6 + 0.4) + spec * vec3(1.0, 1.0, 1.0) * 1.5;
  
  vec3 col = heartCol * heartMask;
  
  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    float orbitAngle = loopTheta + fi * 1.5707963;
    vec2 starPos = vec2(cos(orbitAngle) * 0.42, sin(orbitAngle) * 0.28 + bounce * 0.5);
    vec2 sUV = uv - starPos;
    float dStar = star4SDF(sUV * 4.0);
    float starLight = exp(-abs(dStar) * 35.0) * sparkleGlow;
    vec3 starRGB = hsv2rgb(vec3(fract(candyColor.r + hueShift + fi * 0.25), 0.7, 1.0));
    col += starRGB * starLight * (0.8 + 0.4 * sin(loopTheta * 4.0 + fi));
  }
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
