/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Billowing cosmic dust clouds interlaced with sharp ionized gas filaments drift diagonally across a full-frame deep-space vista dotted with multi-plane pinpoint starlight.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.2,
      "MIN": 0.8,
      "MAX": 6.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 1.3,
      "MIN": 0.4,
      "MAX": 2.5
    },
    {
      "NAME": "uStarfield",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioLow",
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
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale + vec2(t * 0.1, t * 0.05);
  float n = sin(p.x * 2.0) * cos(p.y * 2.0) + sin(p.x * 4.0 - t) * 0.5;
  float cloud = pow(abs(n), 1.5) * uDensity;
  
  float stars = step(0.97, fract(sin(dot(uv, vec2(12.9898, 78.233))) * 43758.5453)) * uStarfield;
  
  vec3 col = vec3(0.15, 0.05, 0.3) * cloud;
  col += vec3(0.0, 0.6, 0.9) * pow(cloud, 2.0);
  col += vec3(1.0, 0.9, 0.8) * stars;
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
