/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Neon Psychedelic Plasma Vortex",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 4.5, "MIN": 1.0, "MAX": 9.0 },
    { "NAME": "colorCycle", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.75, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = cycle * 6.2831853;
  vec2 tCircle = vec2(cos(loopTheta), sin(loopTheta));
  float bass = audioBass * 0.4 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25;

  float r = length(uv) + 0.001;
  float a = atan(uv.y, uv.x);

  float warpA = a + vortexTwist * log(r) - loopTheta;
  vec2 p = vec2(cos(warpA), sin(warpA)) * r * 3.0;

  float v1 = sin(p.x * 2.0 + tCircle.x);
  float v2 = sin(p.y * 2.0 + tCircle.y);
  float v3 = sin((p.x + p.y) * 1.5 + loopTheta + bass);
  float plasma = (v1 + v2 + v3) / 3.0;

  float colorPhase = plasma * colorCycle + loopTheta * 0.5 + hueShift;
  vec3 neon = mix(primaryColor.rgb, secondaryColor.rgb, 0.5 + 0.5 * sin(colorPhase * 3.14159));
  neon += vec3(0.9, 0.95, 1.0) * pow(max(plasma, 0.0), 3.0) * 0.6;

  float vignette = smoothstep(1.3, 0.2, r);
  vec3 col = neon * vignette * glowIntensity;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
