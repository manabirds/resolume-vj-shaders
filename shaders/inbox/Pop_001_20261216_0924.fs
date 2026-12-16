/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "itemScale", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bounceHeight", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.4 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.6, 1.0] },
    { "NAME": "starColor", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.1, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar4(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.7071;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAng = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (1.0 + audioBass * 1.2);

  vec3 col = vec3(0.0);
  vec2 heartP = (uv - vec2(0.0, sin(loopAng) * bounceHeight)) / itemScale;
  heartP.y = -heartP.y + 0.3;
  float dH = sdHeart(heartP);

  // Plump Candy SDF Lighting on Heart
  if (dH < 0.0) {
    vec3 norm = normalize(vec3(heartP.x, heartP.y - 0.5, 0.5 * sqrt(max(0.0, 0.16 - dH * dH))));
    vec3 lDir = normalize(vec3(0.5, 0.8, 1.0));
    float diff = max(dot(norm, lDir), 0.0);
    float spec = pow(max(dot(reflect(-lDir, norm), vec3(0,0,1)), 0.0), 24.0);
    col = heartColor.rgb * (0.6 + diff * 0.5) + vec3(spec * 0.9);
  }
  float heartGlow = 0.015 / (abs(dH) + 0.01);
  col += heartColor.rgb * heartGlow * glowIntensity * 0.4;

  // 4 Orbiting Twinkling Stars
  for (float i = 0.0; i < 4.0; i += 1.0) {
    float aOrb = loopAng + i * 1.570796;
    vec2 sPos = vec2(cos(aOrb), sin(aOrb)) * (itemScale * 1.8 + beat * 0.05);
    float dS = sdStar4(uv - sPos, 0.07);
    float starBeam = 0.005 / (abs(dS) + 0.004);
    col += starColor.rgb * starBeam * glowIntensity;
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
