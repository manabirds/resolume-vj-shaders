/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field with neon edge highlights.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xyz, 0.0, 1.0), c.y);
}

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  
  // Iso projection matrix
  mat2 iso = mat2(1.73205, 1.0, -1.73205, 1.0);
  vec2 gridUV = iso * st * (scale * 0.15);
  
  float t = TIME * speed * 1.5 + phase * 6.2831853 * 0.25;
  
  // Hexagonal/Voxel grid division
  vec2 id = floor(gridUV);
  vec2 f = fract(gridUV);
  
  // Audio reactivity & Wave generation
  float bassBoost = audioBass * 0.5;
  float dist = length(id);
  float height = sin(dist * 0.4 - t * 2.0) * cos(id.x * 0.3 + t) * waveHeight;
  height += (hash21(id) - 0.5) * 0.3 + bassBoost;
  
  // Face segmentation for 2.5D cube
  vec3 faceColor = vec3(0.02); // Dark matte face base
  float edge = 0.0;
  float faceId = 0.0;
  
  // Sub-cube coordinate space
  vec2 p = f - 0.5;
  if (p.y > abs(p.x) * 0.57735) {
    faceId = 1.0; // Top face
    faceColor *= 2.5;
  } else if (p.x > 0.0) {
    faceId = 2.0; // Right face
    faceColor *= 1.2;
  } else {
    faceId = 3.0; // Left face
    faceColor *= 0.6;
  }
  
  // Distance to edges inside cell
  float d1 = abs(p.y - abs(p.x) * 0.57735);
  float d2 = abs(p.x);
  float edgeDist = min(d1, d2);
  edge = smoothstep(0.06, 0.01, edgeDist);
  
  // Color palette mixing
  float colorVal = fract(dist * 0.05 + height * 0.2 + hueShift + TIME * 0.05);
  vec3 neonBase = mix(primaryColor.rgb, secondaryColor.rgb, sin(colorVal * 6.28318) * 0.5 + 0.5);
  neonBase = hsv2rgb(vec3(fract(colorVal + hueShift), 0.85, 1.0));
  
  // Beat pulse boost
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float glow = (edge * 2.0 + pow(edge, 4.0) * 4.0) * edgeGlow * (1.0 + beat * 0.4 + audioHigh);
  
  // Depth shading based on height wave
  float depthShade = clamp((height + waveHeight) / (waveHeight * 2.0), 0.1, 1.0);
  vec3 finalColor = faceColor * depthShade + neonBase * glow * depthShade;
  
  // Vignette background
  float bgVignette = 1.0 - length(st * 0.7);
  finalColor *= max(bgVignette, 0.2);
  
  // Soft highlight compression
  finalColor = finalColor / (1.0 + finalColor * 0.3);
  
  gl_FragColor = vec4(finalColor, 1.0);
}