/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Luminous cosmic gas clouds and delicate ridged ionization filaments drift lazily across deep-space parallax layers speckled with twinkling pinpoint stardust.",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audioBoost = shapeAudio(uAudioLow);

  vec2 p = uv * uScale;
  float n = sin(p.x + t) * cos(p.y - t) + sin(p.x * 2.0 - t * 1.5) * 0.5;
  float filament = pow(1.0 - abs(n), 3.0) * uDensity;
  
  vec3 violet = vec3(0.3, 0.05, 0.6);
  vec3 cyan = vec3(0.0, 0.7, 1.0);
  vec3 gold = vec3(1.0, 0.7, 0.2);
  
  vec3 col = mix(violet, cyan, filament);
  col += gold * pow(filament, 2.0) * (1.0 + audioBoost * 2.0);
  
  float stars = step(0.97, fract(sin(dot(uv, vec2(129.898, 78.233))) * 43758.5453));
  col += vec3(stars) * uStarfield;

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
