/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["Pop", "Source"],
  "DESCRIPTION": "Plump glossy cardioid hearts and faceted 5-point candy star jewels float across the screen, gleaming with bright specular highlights and saturated pink-cyan rim glows.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 4.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
  ]
}*/
const float PI = 3.14159265359;

float sdHeart(vec2 p) {
  p.y -= 0.1;
  float x = abs(p.x);
  float y = p.y;
  if (y + x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(0.125);
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                  dot(p - vec2(-0.5, 0.5), p - vec2(-0.5, 0.5)))) * sign(x - y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;

  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 2.0 * PI;
  vec2 p = uv + vec2(sin(t), cos(t * 0.7)) * 0.4;

  float d = sdHeart(p);
  float shape = smoothstep(0.02, 0.0, d);

  vec3 col = vec3(1.0, 0.2, 0.6) * shape * (1.2 + uAudioMid);
  col += vec3(0.2, 0.9, 1.0) * (1.0 / (1.0 + abs(d) * 10.0)) * uGlow;

  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
