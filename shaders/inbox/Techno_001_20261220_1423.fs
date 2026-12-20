/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Heavy Brutalist Industrial Gates",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.15, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Industrial blast gate sliding offset
  float slide = (0.5 + 0.5 * sin(t)) * 0.15 + beat * 0.05;
  
  // Interlocking Brutalist blocks
  vec2 p = abs(uv);
  float monolith1 = boxSDF(p - vec2(0.55 + slide, 0.0), vec2(gateWidth * 0.5, 0.65));
  float monolith2 = boxSDF(p - vec2(0.75, 0.45), vec2(0.3, 0.25));
  float pillars = min(monolith1, monolith2);
  
  // Structural wireframe truss grooves
  float grooves = sin(uv.y * 36.0) * 0.005;
  float d = pillars + grooves;
  
  // Normal lighting (2.5D SDF bump)
  float eps = 0.005;
  float nx = boxSDF(abs(uv + vec2(eps, 0.0)) - vec2(0.55 + slide, 0.0), vec2(gateWidth * 0.5, 0.65)) - d;
  float ny = boxSDF(abs(uv + vec2(0.0, eps)) - vec2(0.55 + slide, 0.0), vec2(gateWidth * 0.5, 0.65)) - d;
  vec3 n = normalize(vec3(nx / eps, ny / eps, 0.08));
  vec3 lightDir = normalize(vec3(tCircle.x * 0.6, tCircle.y * 0.6, 0.6));
  
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
  
  // Metal body
  vec3 metal = vec3(0.12, 0.14, 0.16) * diff + vec3(0.4, 0.45, 0.5) * spec;
  float shape = smoothstep(0.005, -0.005, d);
  vec3 col = metal * shape;
  
  // Laser beam edge & accents
  float edge = 1.0 - smoothstep(0.0, 0.02, abs(d));
  float beamDist = abs(uv.x) - (0.55 + slide - gateWidth * 0.5);
  float laserCore = 0.004 / (abs(beamDist) + 0.005);
  laserCore += 0.003 / (abs(abs(uv.y) - 0.45) + 0.006);
  
  vec3 laserCol = hsv2rgb(vec3(fract(hueShift + 0.0), 0.85, 1.0)) * accentColor.rgb;
  col += laserCol * (laserCore * laserGlow * (0.8 + beat * 0.8) + edge * 0.7);
  
  // Contrast & alpha
  col = max(col - 0.02, 0.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
