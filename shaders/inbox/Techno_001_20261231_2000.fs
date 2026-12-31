/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Heavy brutalist steel gates and interlocking industrial pistons catch sharp specular glints from an orbiting industrial light source.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  
  vec2 grid = abs(fract(uv * uScale + vec2(0.0, t * 0.2)) - 0.5);
  float line = min(grid.x, grid.y);
  float gate = step(0.3, max(abs(uv.x), abs(uv.y)));
  
  vec3 metal = vec3(0.15, 0.18, 0.22);
  vec3 spec = vec3(0.0, 0.8, 1.0) * (1.0 - smoothstep(0.0, 0.05, line)) * uGlow;
  vec3 redNeon = vec3(1.0, 0.1, 0.2) * (1.0 - smoothstep(0.0, 0.1, abs(uv.x - sin(t)))) * (1.0 + bass * 2.0);
  
  vec3 col = metal * gate + spec + redNeon;
  gl_FragColor = vec4(col, 1.0);
}
