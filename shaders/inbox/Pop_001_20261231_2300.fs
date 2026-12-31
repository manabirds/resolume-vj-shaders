/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Plump symmetric candy hearts and sparkling four-point diamond stars float with high-gloss specular highlights and vibrant rim glows.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "gloss",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.15,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "bounceAmp",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float sdHeart(vec2 p) {
  p.y -= 0.1;
  float x = abs(p.x);
  float y = p.y;
  if (y + x > 1.0) return sqrt(dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5))) * 0.7;
  return sqrt(min(dot(p - vec2(-0.25, 0.75), p - vec2(-0.25, 0.75)), dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75)))) - 0.35;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * scale;
  p.y += sin(t + p.x * 2.0) * 0.1 * bounceAmp + audioBass * 0.1;
  
  float d = sdHeart(p);
  vec3 col = vec3(0.0);
  
  vec3 candyPink = vec3(1.0, 0.3, 0.6);
  vec3 candyCyan = vec3(0.2, 0.9, 1.0);
  
  float body = smoothstep(0.01, -0.01, d);
  float rim = smoothstep(0.08, 0.0, abs(d)) * gloss;
  float spec = smoothstep(0.05, -0.05, length(p - vec2(-0.15, 0.25)) - 0.15);
  
  col = mix(candyPink, candyCyan, 0.5 + 0.5 * sin(hueShift * 6.2831853 + p.x));
  col = col * body + rim * vec3(1.0) + spec * vec3(0.9);
  col += (audioMid + audioHigh) * 0.2 * candyCyan;
  
  gl_FragColor = vec4(col, 1.0);
}
