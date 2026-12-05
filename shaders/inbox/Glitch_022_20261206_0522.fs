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
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 4.0
    },
    {
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "sliceDist",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "twist",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": -2.0,
      "MAX": 2.0
    }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main(void) {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  
  uv *= scale;
  float slice = floor(uv.y * density * 10.0) / (density * 10.0);
  uv.x += sin(slice * 20.0 + t * 2.0) * sliceDist * 0.1;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + t * twist;
  
  float waveR = sin(r * density - t * 3.0 + a);
  float waveG = cos(r * (density + 1.0) - t * 3.2 - a);
  float waveB = sin(r * (density - 0.5) - t * 2.8 + a * 2.0);
  
  vec3 col = vec3(
    smoothstep(0.4, 1.0, abs(waveR)),
    smoothstep(0.4, 1.0, abs(waveG)),
    smoothstep(0.4, 1.0, abs(waveB))
  );
  
  col *= glow;
  
  float grid = abs(sin(uv.x * density * 3.0 + t)) * abs(cos(uv.y * density * 3.0 - t));
  col += vec3(smoothstep(0.8, 0.95, grid) * 0.5);
  
  vec3 baseColor = hsv2rgb(vec3(hueShift + t * 0.05, 0.8, 1.0));
  col *= baseColor;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}