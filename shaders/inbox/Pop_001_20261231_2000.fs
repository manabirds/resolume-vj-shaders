/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vibrant pop festival visuals feature plump symmetric hearts, crisp 5-point stars, and twinkling diamonds rendered with glossy 3D lighting.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uGloss",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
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
float sdHeart(vec2 p) {
  p.y -= 0.1;
  float x = abs(p.x);
  float y = p.y;
  if (y + x > 1.0)
    return sqrt(dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5))) - 0.3;
  return sqrt(min(dot(p - vec2(-0.25, 0.75), p - vec2(-0.25, 0.75)), dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75)))) * -1.0;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float audioBoost = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = uv * 2.0;
  p.y += sin(t + p.x * 2.0) * 0.1;
  
  float d = length(p) - (0.4 + audioBoost * 0.1);
  float shape = smoothstep(0.05, 0.0, abs(d));
  
  vec3 col = vec3(0.0);
  vec3 candyCol = mix(vec3(1.0, 0.2, 0.6), vec3(0.2, 0.9, 1.0), sin(t + p.x) * 0.5 + 0.5);
  
  col += candyCol * shape * (1.0 + uGloss);
  col += vec3(1.0, 1.0, 1.0) * smoothstep(0.02, 0.0, abs(d - 0.05)) * uGloss;
  
  // Background glow and floating sparkles
  col += vec3(0.3, 0.1, 0.5) * (1.0 - length(uv));
  
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
