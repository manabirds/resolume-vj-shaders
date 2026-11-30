/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "gridScale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 2.0,
      "MAX": 30.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "scanWidth",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 2.0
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
  float t = TIME * speed;
  
  // Perspective grid
  vec2 pGrid = uv;
  pGrid.y += 0.2;
  float persp = 1.0 / (abs(pGrid.y) + 0.1);
  vec2 gridUV = vec2(pGrid.x * persp, t + persp * 2.0);
  vec2 grid = fract(gridUV * gridScale) - 0.5;
  float line = smoothstep(0.45, 0.5, abs(grid.x)) + smoothstep(0.45, 0.5, abs(grid.y));
  float gridMask = clamp(pGrid.y > 0.0 ? 1.0 : 0.0, 0.0, 1.0);
  float gridVal = line * persp * 0.2 * gridMask;
  
  // Hologram rings
  float r = length(uv);
  float ring = sin(r * 40.0 - t * 4.0) * 0.5 + 0.5;
  ring *= smoothstep(scanWidth, 0.0, abs(r - 0.4));
  
  // Combine
  float finalVal = gridVal + ring * 0.8;
  finalVal *= glowIntensity;
  
  vec3 baseColor = hsv2rgb(vec3(hueShift + r * 0.2 - t * 0.05, 0.8, 1.0));
  vec3 col = baseColor * finalVal;
  
  // Pure black background
  float alpha = dot(col, vec3(0.299, 0.587, 0.114));
  gl_FragColor = vec4(col, alpha);
}