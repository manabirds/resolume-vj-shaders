/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A supermassive silhouette bends surrounding starlight into a glowing golden accretion ring and atmospheric corona.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uRadius",
      "TYPE": "float",
      "DEFAULT": 0.28,
      "MIN": 0.1,
      "MAX": 0.5
    },
    {
      "NAME": "uSwirl",
      "TYPE": "float",
      "DEFAULT": 1.8,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uCorona",
      "TYPE": "float",
      "DEFAULT": 7.5,
      "MIN": 2.0,
      "MAX": 20.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float activeRadius = uRadius + audioMod * 0.05;
  
  if (r < activeRadius) {
    gl_FragColor = vec4(0.0, 0.0, 0.0, uAlphaMode ? 0.0 : 1.0);
    return;
  }
  
  float swirlTheta = theta + uSwirl / max(r, 0.05) - t * 1.5 + tCircle.x * 0.2;
  float fbm = sin(swirlTheta * 8.0 + r * 15.0 - t * 3.0) * 0.5 + 0.5;
  fbm += cos(swirlTheta * 16.0 - r * 30.0 + t * 2.0) * 0.25;
  
  float coronaFalloff = exp(-abs(r - activeRadius) * uCorona) * (1.0 + audioMod * 2.0);
  
  vec3 col = vec3(0.0);
  vec3 cyan = vec3(0.1, 0.7, 0.9);
  vec3 gold = vec3(1.0, 0.75, 0.2);
  vec3 white = vec3(1.0, 1.0, 1.0);
  
  col += cyan * coronaFalloff * 0.8;
  col += gold * fbm * coronaFalloff * 1.5;
  col += white * pow(fbm, 4.0) * coronaFalloff * 2.0;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  
  gl_FragColor = vec4(col, alpha);
}
