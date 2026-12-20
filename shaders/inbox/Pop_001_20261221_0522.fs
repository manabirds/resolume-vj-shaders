/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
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
      "DEFAULT": 2.5,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.1,
      "MAX": 1.5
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
float sdHeart(vec2 p) {
    p.y -= 0.2;
    float x = abs(p.x);
    float y = p.y;
    if (y + x > 1.0)
        return sqrt(dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5))) - 0.707;
    return sqrt(min(dot(p - vec2(-0.5, 1.0), p - vec2(-0.5, 1.0)),
                    dot(p - vec2(0.5, 1.0), p - vec2(0.5, 1.0)))) * sign(p.x - p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec2 p = uv * uScale;
  p += vec2(sin(t)*0.3, cos(t*0.7)*0.3);
  
  float d = sdHeart(p * 1.5);
  float bassPulse = 1.0 + uAudioBass * 0.4;
  
  vec3 col = vec3(0.05, 0.02, 0.1);
  
  vec3 heartColor = vec3(1.0, 0.3, 0.6) * bassPulse;
  float heartMask = smoothstep(0.02, -0.02, d);
  
  float specular = pow(max(0.0, 1.0 - abs(d + 0.2) * 3.0), 2.0);
  
  col = mix(col, heartColor + vec3(specular * uGlow), heartMask);
  
  vec2 gridUV = fract(p * 2.0) - 0.5;
  float sparkle = 0.03 / length(gridUV);
  col += vec3(0.9, 0.8, 1.0) * smoothstep(0.5, 1.0, sparkle) * 0.5;
  
  col *= smoothstep(1.2, 0.2, length(uv));

  gl_FragColor = vec4(col, 1.0);
}
