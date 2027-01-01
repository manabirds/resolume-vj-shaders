/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Deep-space ionized gas filaments and glowing stardust drift through an infinite cosmic expanse of shifting color.",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec2 p = uv * uScale + vec2(sin(t * 0.5), cos(t * 0.3)) * 0.5;
  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float n1 = sin(p.x * 2.0 + t) * cos(p.y * 2.0 - t);
  float n2 = sin(p.x * 4.0 - t * 1.5) * sin(p.y * 4.0 + t * 1.2);
  float density = pow(1.0 - abs(n1 * n2), 3.0) * uDensity * (1.0 + audioMod * 1.5);
  
  float stars = step(0.97, fract(sin(dot(uv * 43.2, vec2(12.9898, 78.233))) * 43758.5453)) * uStarfield;
  
  vec3 col = 0.5 + 0.5 * cos(density * 3.14159265 + vec3(0.0, 1.5, 3.0) + t);
  col *= density;
  col += vec3(stars);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
