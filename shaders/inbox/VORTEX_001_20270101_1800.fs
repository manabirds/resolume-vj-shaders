/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A dense logarithmic spiral pulls luminous gas streams inward toward a central singularity with intense rotational torque.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0,0)), hash(i + vec2(1,0)), f.x),
             mix(hash(i + vec2(0,1)), hash(i + vec2(1,1)), f.x), f.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.78539816;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float logR = log(max(r, 0.001)) * uSpiral - theta * uArms + t;
  
  float n = noise(vec2(logR, theta * 2.0 - t));
  float plasma = pow(1.0 - abs(n * 2.0 - 1.0), 2.5);
  float bass = shapeAudio(uAudioLow);
  
  vec3 col = mix(vec3(0.0, 0.5, 1.0), vec3(0.6, 0.1, 0.9), plasma);
  col += vec3(1.0, 0.8, 0.2) * plasma * bass;
  col *= uGlow / (r + 0.2);
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
