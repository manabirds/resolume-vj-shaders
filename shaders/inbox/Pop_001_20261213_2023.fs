/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Pop Candy Hearts and Twinkling Diamond Stars",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyPink", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] },
    { "NAME": "pastelYellow", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.3, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProgress * 6.2831853;
  
  // Central Bouncing Glossy Heart
  vec2 hUv = uv - vec2(0.0, sin(loopAngle) * 0.08 + 0.05);
  float s = heartSize * (1.0 + 0.12 * beatPulse);
  vec2 scaledUv = hUv / s;
  scaledUv.y = -scaledUv.y + 0.45; // Orient heart upright
  
  float d = sdHeart(scaledUv) * s;
  vec3 col = vec3(0.0);
  
  if (d < 0.0) {
    // 2.5D Glossy Candy Shading
    vec2 normal2D = normalize(vec2(dFdx(d), dFdy(d)) + vec2(0.0001));
    vec3 N = vec3(normal2D, sqrt(max(0.0, 1.0 - dot(normal2D, normal2D))));
    vec3 L = normalize(vec3(cos(loopAngle), 0.8, sin(loopAngle)));
    
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    float rim = pow(1.0 - abs(N.z), 2.5);
    
    vec3 candy = mix(candyPink.rgb, vec3(1.0, 0.6, 0.85), clamp(-d / s, 0.0, 1.0));
    col = candy * (0.5 + 0.5 * diff) + vec3(1.0) * spec * 0.9 + pastelYellow.rgb * rim * 0.6;
  }
  
  // Heart Rim Glow
  col += candyPink.rgb * (0.01 / (abs(d) + 0.02)) * sparkleGlow * 0.6;
  
  // 4-point Diamond Twinkle Sparkles
  for (float i = 0.0; i < 4.0; i += 1.0) {
    float ang = loopAngle + i * 1.5707963;
    vec2 spPos = vec2(cos(ang) * 0.55, sin(ang * 2.0) * 0.35);
    vec2 sUv = abs(uv - spPos);
    float star = 0.003 / (sUv.x * sUv.y + 0.001);
    star *= smoothstep(0.2, 0.0, length(uv - spPos));
    col += pastelYellow.rgb * star * sparkleGlow * (0.6 + 0.4 * sin(loopAngle * 3.0 + i));
  }
  
  if (hueShift > 0.001) {
    col = mix(col, col.grb, hueShift);
  }
  
  col = clamp(col, 0.0, 1.2);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
