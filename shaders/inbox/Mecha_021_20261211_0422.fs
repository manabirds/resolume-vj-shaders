/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.55,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "gearDensity",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 16.0
    },
    {
      "NAME": "coreSize",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  
  float r = length(uv) * coreSize;
  float a = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  
  float gearAngle = a * gearDensity + t;
  float teeth = sin(gearAngle);
  float gearShape = smoothstep(0.3, 0.35, r) * smoothstep(0.6, 0.55, r);
  float gearMask = step(0.0, teeth) * gearShape;
  
  float ringDist = abs(r - 0.4);
  float ring = smoothstep(0.03, 0.0, ringDist);
  
  float coreDist = abs(r - 0.2);
  float core = smoothstep(0.05, 0.0, coreDist) * (0.8 + 0.2 * sin(t * 4.0));
  
  vec3 mechaCol = hsv2rgb(vec3(hueShift, 0.8, 1.0));
  vec3 energyCol = hsv2rgb(vec3(hueShift - 0.2, 0.9, 1.0));
  
  col += mechaCol * gearMask * 0.8;
  col += mechaCol * ring * 1.2;
  col += energyCol * core * (1.0 + audioBass * 1.5);
  
  float crosshair = smoothstep(0.005, 0.0, abs(uv.x)) * step(r, 0.5) + smoothstep(0.005, 0.0, abs(uv.y)) * step(r, 0.5);
  col += energyCol * crosshair * 0.5;
  
  col *= glowIntensity;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
