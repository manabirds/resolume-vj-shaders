/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cubeScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.7, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Isometric projection coordinates
  vec2 iso = vec2(uv.x * 1.7320508 + uv.y, -uv.x * 1.7320508 + uv.y) * (cubeScale * 0.5);
  vec2 id = floor(iso);
  vec2 f = fract(iso) - 0.5;
  
  // Height wave simulation with seamless looping time
  float distCenter = length(id * 0.12);
  float w = sin(distCenter * 2.5 - loopT) * cos(id.x * 0.35 + loopT * 0.5) * waveHeight;
  w += beat * 0.25 * sin(id.y * 0.4 - loopT);
  
  // Hexagonal isometric cube face division
  vec3 faceCol = vec3(0.0);
  float edge = 0.0;
  float d1 = abs(f.x + f.y);
  float d2 = abs(f.x);
  float d3 = abs(f.y);
  
  // Top, Left, and Right faces with directional shading
  float shade = 0.25;
  if (f.y > abs(f.x) * 0.577) {
    shade = 0.85 + w * 0.15; // Top face
    edge = smoothstep(0.06, 0.0, abs(f.y - 0.48));
  } else if (f.x > 0.0) {
    shade = 0.55 + w * 0.1; // Right face
    edge = smoothstep(0.06, 0.0, abs(f.x - 0.48));
  } else {
    shade = 0.35 + w * 0.08; // Left face
    edge = smoothstep(0.06, 0.0, abs(-f.x - 0.48));
  }
  
  // Internal diagonal edge detection
  edge = max(edge, smoothstep(0.05, 0.0, min(abs(f.y - f.x * 0.577), abs(f.y + f.x * 0.577))));
  
  vec3 baseTone = mix(primaryColor.rgb, accentColor.rgb, clamp(0.5 + 0.5 * sin(distCenter - loopT + hueShift * 6.28), 0.0, 1.0));
  vec3 finalColor = baseTone * (shade * 0.4);
  finalColor += baseTone * edge * edgeGlow * (1.2 + audioHigh * 0.8);
  finalColor *= smoothstep(1.3, 0.2, length(uv)); // Negative space vignette
  
  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
