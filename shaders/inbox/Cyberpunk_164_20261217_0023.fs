/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D Neon Hexagon Gate Tunnel for Mainstage EDM",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
  vec3 k = vec3(-0.8660254, 0.5, 0.57735027);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  float minDim = min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / minDim;
  
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass);
  
  float angle = atan(uv.y, uv.x);
  float radius = length(uv);
  
  // Perspective mapping for tunnel
  float z = 1.0 / (radius + 0.001) + loopProgress * gateDensity;
  float zCell = floor(z);
  float zFrac = fract(z);
  
  // Twist effect down the tunnel
  float rot = angle + zCell * twist * 0.2 + sin(t) * 0.3;
  vec2 gateUV = vec2(cos(rot), sin(rot)) * (radius * z);
  
  // Distance to hexagon frame
  float d = abs(sdHexagon(gateUV, 0.8)) - 0.03;
  float edge = smoothstep(0.08, 0.0, d);
  float glow = 0.015 / (abs(d) + 0.005) * glowIntensity;
  
  // Color mix along the tunnel
  float colorMix = sin(zCell * 0.5 + t) * 0.5 + 0.5;
  vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, colorMix);
  
  vec3 col = baseCol * (edge + glow) * (1.0 + beat * 0.6);
  col *= smoothstep(0.0, 0.2, radius); // Center fading for depth visual clarity
  
  // Hue Shift adjustment
  col = hsv2rgb(hsv2rgb(col).rgb + vec3(hueShift, 0.0, 0.0));
  
  // Layer 3 Additive Alpha processing
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
