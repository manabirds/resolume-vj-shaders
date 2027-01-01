/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A dense grid of towering obsidian pillars pulses rhythmically with vertical traveling sine waves, tipped with razor-sharp cyan and magenta 3D corner bevels.",
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0},
    {"NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8},
    {"NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5},
    {"NAME": "audioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.78539816;
  float kick = pow(clamp(audioLow, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  vec2 p = uv * gridScale + vec2(0.0, t * 2.0);
  vec2 id = floor(p);
  vec2 f = fract(p) - 0.5;
  
  float distFromCenter = length(uv);
  float wave = sin(id.x * 0.5 + id.y * 0.5 + t + kick * 2.0) * waveHeight;
  float height = 0.5 + wave;
  
  float box = max(abs(f.x), abs(f.y));
  float edge = smoothstep(0.42, 0.48, box) * smoothstep(0.5, 0.44, box);
  
  vec3 topColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.0, 0.8), fract(id.x * 0.1 + id.y * 0.1));
  vec3 faceColor = vec3(0.02, 0.03, 0.06) * (1.0 - height * 0.5);
  
  col = mix(faceColor, topColor * glowIntensity * (1.0 + kick), edge * smoothstep(0.0, 0.2, height));
  col += vec3(0.0, 0.4, 0.7) * (0.1 / (abs(box - 0.45) + 0.02)) * (0.5 + height * 0.5);
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
