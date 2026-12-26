/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Plump symmetric hearts, crisp stars, and twinkling diamond bokes float in a vibrant festival scene featuring high-gloss candy shading and specular highlights.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "uGloss",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioHigh",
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
  if (y + x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(0.125);
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - vec2(-0.5, 0.75), p - vec2(-0.5, 0.75)))) * -1.0;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * speed, 8.0);

  vec2 p = uv;
  p.y += sin(t + p.x * 2.0) * 0.1;
  float hDist = sdHeart(p);

  vec3 col = vec3(0.0);
  float shape = smoothstep(0.02, -0.02, hDist);
  vec3 candyColor = vec3(1.0, 0.3, 0.6) * shape;
  
  float specular = pow(clamp(1.0 - length(p - vec2(-0.1, 0.4)), 0.0, 1.0), 8.0) * uGloss;
  col = candyColor + vec3(specular);
  
  col += vec3(0.1, 0.2, 0.4) * (1.0 - length(uv) * 0.2);
  gl_FragColor = vec4(col, 1.0);
}
