/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "industrialDetail", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Sliding hydraulic gate motion
  float slide = sin(t) * 0.15 + beat * 0.05;
  vec2 p = uv;
  p.x = abs(p.x) - (gateWidth + slide);
  
  // 2.5D Monolith slab SDF
  vec2 dBox = abs(p) - vec2(0.35, 0.75);
  float d = max(dBox.x, dBox.y);
  
  // Industrial ribbed panel grooves
  float ribs = sin(p.y * industrialDetail + cos(t) * 2.0);
  float normalZ = mix(0.7, 0.3, clamp(d * 8.0, 0.0, 1.0));
  vec3 n = normalize(vec3(-sign(p.x) * clamp(-dBox.x * 10.0, -1.0, 1.0), ribs * 0.4, normalZ));
  
  // Orbiting 3D point light for metallic brushed highlights
  vec3 lightPos = vec3(sin(t * 2.0) * 0.8, cos(t * 1.5) * 0.8, 0.6);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
  
  // Sharp metallic tone
  vec3 metalCol = vec3(0.12, 0.14, 0.16) * diff + vec3(0.7, 0.8, 0.9) * spec * 0.8;
  vec3 finalColor = metalCol * step(d, 0.0);
  
  // Laser beam edge accents
  float beamDist = abs(abs(uv.x) - (gateWidth + slide + 0.01));
  float laser = 0.003 / (beamDist + 0.002) * laserGlow;
  vec3 beamCol = mix(primaryColor.rgb, accentColor.rgb, 0.5 + 0.5 * sin(t + uv.y * 3.0));
  beamCol = hsv2rgb(fract(vec3(hueShift + 0.5, 0.8, 1.0))) * laser;
  
  // Horizontal circuit beams
  float hRay = 0.002 / (abs(uv.y - sin(uv.x * 6.0 + t * 4.0) * 0.1) + 0.004) * (0.4 + beat);
  finalColor += beamCol + accentColor.rgb * hRay;
  
  // Pure black negative space overlay
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.4, 0.0, 1.0);
  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), alpha);
}
