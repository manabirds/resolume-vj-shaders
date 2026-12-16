/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Metal Gates & Industrial Laser Array",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  float minDim = min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / minDim;
  
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass);
  
  // Sliding heavy blast gates
  float gateMotion = sin(t + floor(uv.y * 6.0)) * 0.2;
  vec2 p = uv;
  p.x += sign(p.x) * gateMotion;
  
  float gateDist = abs(abs(p.x) - gateWidth);
  float gateMask = smoothstep(0.02, 0.0, gateDist);
  
  // 2.5D Normal lighting simulation for brushed-metal specular effect
  vec3 normal = normalize(vec3(cos(p.x * 20.0), sin(p.y * 20.0), 0.5));
  float lightAng = (lightAngle + tCircle.x * 0.1) * 6.2831853;
  vec3 lightDir = normalize(vec3(cos(lightAng), sin(lightAng), 1.0));
  
  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), 16.0) * specularGlow;
  
  vec3 metal = vec3(0.15, 0.17, 0.2) * diff + vec3(spec);
  vec3 col = metal * gateMask;
  
  // High-contrast neon laser rim lines
  float rim = 0.003 / (abs(gateDist) + 0.001) * specularGlow;
  vec3 laserCol = accentColor.rgb * rim * (1.0 + beat * 0.8);
  col += laserCol;
  
  // Hue Shift adjustment
  col = hsv2rgb(hsv2rgb(col).rgb + vec3(hueShift, 0.0, 0.0));
  
  // Layer 3 Additive Alpha calculation
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
