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
      "DEFAULT": 0.33,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "pulse",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "lightAngle",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": -3.14,
      "MAX": 3.14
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
  uv *= scale;
  
  float t = TIME * speed;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  
  // Reactor core rings
  float core = abs(sin(r * 15.0 - t * 4.0 + sin(a * 4.0) * pulse));
  core = smoothstep(0.8, 1.0, core);
  
  // Rotating gears / turbine blades
  float blades = sin(a * complexity + t * 2.0) * 0.5 + 0.5;
  float gearMask = smoothstep(0.3, 0.32, r) * smoothstep(0.8, 0.78, r);
  float gear = blades * gearMask;
  
  // Laser reticle / crosshairs
  float reticle = abs(sin(r * 30.0 - t * 6.0)) * smoothstep(0.9, 0.95, r);
  float crosshair = step(0.98, abs(sin(a * 2.0))) * step(0.4, r) * step(r, 0.85);
  
  // Combine elements with normal-like lighting pseudo-shading
  float pattern = core * 1.5 + gear * 1.2 + reticle * 0.8 + crosshair * 1.0;
  pattern *= smoothstep(1.5, 0.2, r);
  
  vec3 baseColor = hsv2rgb(vec3(hueShift + r * 0.2 - t * 0.05, 0.8, 1.0));
  col = baseColor * pattern * glowIntensity;
  
  // Specular bright edge
  float spec = pow(max(0.0, 1.0 - abs(r - 0.5) * 5.0), 4.0);
  col += vec3(1.0, 0.9, 0.8) * spec * 0.8;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}