/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "beamIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "tunnelPerspective", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  
  // Camera movement and perspective setup
  vec3 ro = vec3(0.0, 1.0, t * 4.0);
  vec3 rd = normalize(vec3(uv * tunnelPerspective, -1.0));
  
  // Pitch camera slightly down to see the grid highway
  float pitch = 0.25;
  mat2 rotX = mat2(cos(pitch), sin(pitch), -sin(pitch), cos(pitch));
  rd.yz = rotX * rd.yz;
  
  vec3 col = vec3(0.0);
  
  // Ground Grid Floor Plane (y = 0)
  if (rd.y < 0.0) {
    float dist = (ro.y - 0.0) / (-rd.y);
    vec3 hitPos = ro + rd * dist;
    
    // Infinite synthwave grid effect
    vec2 gUV = hitPos.xz * gridDensity * 0.5;
    vec2 grid = abs(fract(gUV - 0.5) - 0.5) / fwidth(gUV);
    float line = min(grid.x, grid.y);
    float gridLine = 1.0 - min(line, 1.0);
    
    // Grid glow and fade into distance
    float fog = exp(-dist * 0.04);
    vec3 baseHue = hsv2rgb(vec3(fract(hueShift + hitPos.z * 0.02), 0.85, 1.0));
    col += baseHue * gridLine * glowIntensity * fog * 1.5;
    col += baseHue * 0.15 * fog; // Floor ambient bloom
  }
  
  // Volumetric Laser Fan Beams crossing the screen
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float angle = sin(t * 0.5 + fi * 1.2) * 1.5;
    vec3 beamDir = normalize(vec3(sin(angle), cos(angle) * 0.3 - 0.2, -1.0));
    
    // Closest distance between camera ray and beam line
    vec3 crossDir = cross(rd, beamDir);
    float d = abs(dot(ro - vec3(0.0, 1.5, ro.z - 2.0), crossDir)) / length(crossDir);
    
    float beamGlow = 0.008 / (d + 0.003);
    vec3 beamColor = hsv2rgb(vec3(fract(hueShift + fi * 0.18 + 0.5), 0.9, 1.0));
    col += beamColor * beamGlow * beamIntensity * glowIntensity;
  }
  
  // Central Pulsing Horizon Core
  float horizon = length(uv - vec2(0.0, -0.1));
  float coreGlow = 0.03 / (horizon + 0.05);
  vec3 coreColor = hsv2rgb(vec3(fract(hueShift + 0.3), 0.7, 1.0));
  col += coreColor * coreGlow * glowIntensity;
  
  // Tone mapping for bright visuals without pure white clipping
  col = col / (1.0 + col * 0.5);
  
  // Full opacity layer output
  gl_FragColor = vec4(col, 1.0);
}