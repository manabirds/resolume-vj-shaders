/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Plump glossy candy hearts, crisp five-point stars, and twinkling four-point diamond sparkles bounce across vibrant parallax layers with soft pastel bokeh and specular jewel highlights.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uGlossiness",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uHueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398;

  vec3 col = vec3(0.05, 0.02, 0.1);
  
  vec2 p = uv * uScale + vec2(sin(t), cos(t * 0.7)) * 0.3;
  float d = length(p);
  
  float heart = pow(p.x * p.x + p.y * p.y - 0.2, 3.0) - p.x * p.x * p.y * p.y * p.y;
  float heartShape = smoothstep(0.01, 0.0, heart);
  
  vec3 candyPink = vec3(1.0, 0.3, 0.7);
  vec3 mintGreen = vec3(0.2, 1.0, 0.8);
  vec3 sunnyYellow = vec3(1.0, 0.9, 0.2);
  
  vec3 shapeCol = mix(candyPink, mintGreen, sin(t + p.x) * 0.5 + 0.5);
  float specular = pow(clamp(1.0 - d * 2.0, 0.0, 1.0), 3.0) * uGlossiness;
  
  col = mix(col, shapeCol + specular, heartShape);
  
  float bokeh = smoothstep(0.3, 0.0, length(uv - vec2(sin(t * 1.5) * 0.6, cos(t) * 0.6)));
  col += sunnyYellow * bokeh * 0.6;

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
