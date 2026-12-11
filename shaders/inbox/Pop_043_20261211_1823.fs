/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "bokehCount", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 30.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gloss", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float heartSDF(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                  dot(p - 0.5 * vec2(p.x + p.y, p.x + p.y), p - 0.5 * vec2(p.x + p.y, p.x + p.y)))) * sign(p.x - p.y);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398 + phase * 6.283185;
  
  // Pulsing Heart Pos
  vec2 hPos = st;
  hPos.y -= sin(t * 2.0) * 0.05 + audioBass * 0.1;
  float scale = heartSize * (1.0 + 0.15 * sin(t * 4.0));
  vec2 p = hPos / scale;
  p.y -= 0.15;
  
  float d = heartSDF(p);
  float heartMask = smoothstep(0.01, 0.0, d);
  
  // 3D Specular Lighting on Heart
  vec3 norm = normalize(vec3(p, sqrt(max(0.0, 1.0 - dot(p, p)))));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.0));
  float spec = pow(max(0.0, dot(reflect(-lightDir, norm), vec3(0,0,1))), 20.0) * gloss;
  
  vec3 heartCol = hsv2rgb(vec3(hueShift, 0.8, 1.0)) * heartMask;
  heartCol += vec3(spec) * heartMask;
  
  // Sparkle Bokeh Particles
  vec3 bokeh = vec3(0.0);
  for (float i = 0.0; i < 15.0; i++) {
    if (i >= bokehCount) break;
    float angle = i * 0.4188 + t * 0.5;
    vec2 bPos = vec2(sin(angle * 1.3), cos(angle * 0.7)) * 0.6;
    float bDist = length(st - bPos);
    float bSize = 0.03 + 0.02 * sin(i + t);
    bokeh += hsv2rgb(vec3(hueShift + i * 0.05, 0.7, 1.0)) * smoothstep(bSize, 0.0, bDist) * 0.5;
  }
  
  vec3 finalCol = heartCol + bokeh;
  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.2, 0.0, 1.0);
  
  gl_FragColor = vec4(finalCol, alpha);
}
