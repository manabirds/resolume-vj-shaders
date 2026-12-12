/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Festival Neon Hexagon Tunnel & Laser Fans",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDepthSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "laserFanCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryNeon", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryNeon", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.7, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec3 col = vec3(0.0);

  // Rapid Rushing Hexagonal Neon Gates
  for (float i = 0.0; i < 7.0; i++) {
    float progress = fract(i / 7.0 + (TIME * speed * gateDepthSpeed * 0.125));
    float scale = pow(progress, 2.5) * 2.2; // Perspective expansion
    float d = abs(sdHexagon(uv, scale)) - (0.006 * progress + 0.002);
    float bloom = (0.008 * progress) / (abs(d) + 0.008);
    vec3 gateColor = mix(primaryNeon.rgb, secondaryNeon.rgb, fract(i * 0.3 + tLoop * 0.2));
    col += gateColor * bloom * smoothstep(0.05, 0.35, progress) * (1.0 + beat * 0.7);
  }

  // Mirror-Symmetric Concert Laser Fans
  vec2 lUV = vec2(abs(uv.x), uv.y);
  float a = atan(lUV.y + 0.5, lUV.x); // Laser projector base below screen
  float fan = abs(sin(a * laserFanCount - tLoop * 2.0));
  float laserBeams = smoothstep(0.05, 0.0, fan) * smoothstep(0.1, 1.2, length(uv));
  col += secondaryNeon.rgb * laserBeams * 0.8 * glowIntensity;

  // Reflective stage floor line
  float floorLine = smoothstep(0.008, 0.0, abs(uv.y + 0.45));
  col += primaryNeon.rgb * floorLine * 0.5;

  // Hue rotation
  float hA = hueShift * 6.2831853;
  mat2 rot = mat2(cos(hA), -sin(hA), sin(hA), cos(hA));
  col.rg = rot * col.rg;
  col = abs(col) * glowIntensity;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
