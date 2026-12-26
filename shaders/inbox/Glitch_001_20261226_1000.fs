/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Violent horizontal slice displacements tear scrolling neon data bands across the viewport as phase-shifted RGB chromatic ripples flicker with raw sync-loss energy.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uIntensity",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float slice = step(0.92, fract(sin(uv.y * 40.0 + t * 5.0) * 43758.5453));
  float shift = (slice - 0.5) * uIntensity * 0.1;
  
  float r = step(0.5, fract(uv.x * 12.0 + t * 2.0 + shift));
  float g = step(0.5, fract(uv.x * 12.0 + t * 2.0));
  float b = step(0.5, fract(uv.x * 12.0 + t * 2.0 - shift));
  
  vec3 col = vec3(r, g, b) * uGlow;
  col *= (1.0 - abs(uv.y - 0.5) * 1.2);
  col = acesApprox(col);
  
  gl_FragColor = vec4(col, 1.0);
}
