/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Candy Pop Hearts & Sparkles",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "bounce", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                  dot(p - 0.5 * vec2(p.x + p.y, p.y - p.x), p - 0.5 * vec2(p.x + p.y, p.y - p.x)))) * sign(p.x - p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * tau;
  
  vec2 p = uv * 2.5 / heartScale;
  p.y -= abs(sin(t)) * bounce - 0.3;
  
  float d = sdHeart(p);
  float heartMask = smoothstep(0.02, 0.0, d);
  
  // Glossy 3D Highlight
  vec2 specPos = p - vec2(-0.15, 0.3);
  float highlight = smoothstep(0.2, 0.0, length(specPos)) * heartMask;
  
  vec3 heartCol = 0.5 + 0.5 * cos(vec3(0.0, 1.0, 2.0) + t + hueShift * tau);
  heartCol = mix(heartCol, vec3(1.0), 0.3); // Bright pastel
  
  vec3 finalCol = mix(vec3(0.0), heartCol, heartMask) + highlight;
  finalCol *= glowIntensity;
  
  gl_FragColor = vec4(finalCol, 1.0);
}
