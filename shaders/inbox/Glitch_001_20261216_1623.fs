/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB Chromatic Split & Cyber Data-Stream Glitch",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 40.0 },
    { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopT = mod(TIME * speed, 8.0) / 8.0 * tau;
  
  float sliceId = floor(uv.y * sliceFrequency);
  float sliceNoise = hash(sliceId + floor(loopT * 10.0));
  float shift = step(0.8, sliceNoise) * (sliceNoise - 0.5) * splitAmount * (1.0 + audioBass);
  
  vec2 rUV = uv + vec2(shift, 0.0);
  vec2 gUV = uv;
  vec2 bUV = uv - vec2(shift, 0.0);
  
  float rPattern = sin(rUV.x * 20.0 + loopT * 5.0) * sin(rUV.y * 10.0);
  float gPattern = sin(gUV.x * 20.0 - loopT * 3.0) * cos(gUV.y * 12.0);
  float bPattern = cos(bUV.x * 20.0 + loopT * 4.0) * sin(bUV.y * 8.0);
  
  vec3 col = vec3(
    smoothstep(0.1, 0.2, rPattern),
    smoothstep(0.1, 0.2, gPattern),
    smoothstep(0.1, 0.2, bPattern)
  );
  
  vec3 tint = hsv2rgb(vec3(fract(hueShift + uv.y * 0.2), 0.8, 1.0));
  col *= tint;
  
  float stream = step(1.0 - streamDensity * 0.1, hash(floor(uv.x * 50.0) + floor(loopT * 20.0)));
  col += vec3(0.8, 1.0, 0.9) * stream * (0.5 + audioHigh * 0.5);
  
  gl_FragColor = vec4(col, 1.0);
}
