/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Bright, cute, vibrant Pop festival VJ visual with glossy candy/jewel 3D lighting.",
  "CREDIT": "VJ Artist",
  "CATEGORIES": ["Pop"],
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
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
    return sqrt(dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5))) - 0.707;
  return sqrt(min(dot(p - vec2(-0.25, 0.75), p - vec2(-0.25, 0.75)),
                  dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)))) * 
         ((p.x + p.y < 0.0) ? -1.0 : 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  uv *= uScale;
  uv += vec2(sin(tLoop), cos(tLoop)) * 0.2;
  
  float heartDist = sdHeart(uv * 2.0);
  float heart = smoothstep(0.02, 0.0, heartDist);
  
  vec3 col = vec3(0.0);
  vec3 pinkCol = vec3(1.0, 0.4, 0.7) * (1.0 + audioBoost);
  vec3 bgCol = vec3(0.1, 0.05, 0.2) + 0.1 * sin(uv.xyx + tLoop);
  
  col = mix(bgCol, pinkCol, heart);
  
  // Glossy highlight
  float spec = smoothstep(0.05, 0.0, abs(heartDist - 0.05)) * step(uv.y, 0.0);
  col += vec3(1.0, 0.9, 1.0) * spec * 0.8;
  
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
